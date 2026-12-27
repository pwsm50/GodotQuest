# Twilight · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Alton Daleson](#t05380) · [Bella Stremi](#t05381) · [Bolli Hillfoot](#t05382) · [Brodlan Remdo](#t05383) · [Brolan Geppal](#t05384) · [Derron Gramjon](#t05385) · [Edgar Lemoof](#t05386) · [Elisah Astari](#t05387) · [Ellen Daleson](#t05388) · [Frantip Dalonus](#t05389) · [Galdara Swiftwind](#t05390) · [Gazoon Noihzog](#t05391) · [Hafron Jelnen](#t05392) · [Herald Shelia Gransith](#t05393) · [Jalor Housip](#t05394) · [Jilan Tollun](#t05395) · [Lara Trueseer](#t05396) · [Latrag Darkaxe](#t05397) · [Legionnaire Allise](#t05398) · [Legionnaire Eandalion](#t05399) · [Legionnaire Frankulus](#t05400) · [Legionnaire Halle](#t05401) · [Legionnaire Kayn](#t05402) · [Liteema Agner](#t05403) · [Rilla Quickeyes](#t05404) · [Sarah Jelnen](#t05405) · [Tamben Prinon](#t05406) · [Tergus Raslin](#t05407) · [Trallen Grimhammer](#t05408) · [Trevor Nalinson](#t05409) · [Trizpo Tobbnokcog](#t05410) · [Valana Broms](#t05411) · [Vornol Transon](#t05412) · [Xavier Sendorn](#t05413)

## T05380

**Alton Daleson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua)

NPC candidates 170151

**Inputs** · hail / armor / ranger / axe / boots / bracer / greaves / helm / mail / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L3) Jern's, Rest, Jern, Katta, Castellum, generations, proprietor, grandaddy, anything, hesitate · greeting |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L5) \[ranger\] · generations, running, family, ranger, return · request |
| event\_say · 6 | e.message:findi("ranger") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L7) \[Helm / Mail / Vambraces / Greaves / Bracer / Boots / Axe\] · Excellent, Woodsman's, Helm, Woodsmand's, Mail, Vambraces, Greaves, Bracer, Boots, Axe, Ellen, interested, errands, she'll |
| event\_say · 8 | e.message:findi("axe") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L9) Woodsman's, Axe, fossilized, naturalist, ancient, pottery, aquire |
| event\_say · 10 | e.message:findi("boots") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L11) Woodsman's, Boots, acquire, gilded, timber, items, jewel |
| event\_say · 12 | e.message:findi("bracer") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L13) Woodsman's, Bracer, lightning, acquire, items, jewel, lakes |
| event\_say · 14 | e.message:findi("greaves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L15) Woodsman's, Greaves, acquire, astral, oceans, stones, items |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L17) Woodsman's, Helm, acquire, covered, leaves, cloud, frost |
| event\_say · 18 | e.message:findi("mail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L19) Woodsman's, Mail, acquire, forests, frozen, brain, items |
| event\_say · 20 | e.message:findi("vambraces") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L21) Woodsman's, Vambraces, mountains, solstice, acquire, meteor, items |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Ancient Pottery #5852 + Fossilized Skull #5853 + Mark of the Naturalist #5851 + Sun Jewel #4488 | FactionReward FactionReward e • QuestReward Woodsman's Axe #3958 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Gilded Steel Rod #5695 + Mark of Timber #5694 + Star Jewel #4490 | FactionReward FactionReward e • QuestReward Woodsman's Boots #3952 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Lightning Dust #5693 + Mark of Lakes #5692 + Moon Jewel #4489 | FactionReward FactionReward e • QuestReward Woodsman's Bracer #3951 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Astral Jewel #4494 + Cat Skin Pouch #5689 + Mark of Oceans #5687 + Pouch of Fire Stones #5688 | FactionReward FactionReward e • QuestReward Woodsman's Greaves #3949 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Cloud Jewel #4491 + Frost Covered Leaf #5679 + Mark of Leaves #5678 + Sea Grass #5680 | FactionReward FactionReward e • QuestReward Woodsman's Coif #3946 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Frozen Vial #5682 + Mark of Forests #5681 + Sky Jewel #4492 + Tro Jeg Brain #5683 | FactionReward FactionReward e • QuestReward Woodsman's Mail #3947 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Mark of Mountains #5684 + Meteor Jewel #4493 + Solstice Rune #5686 + Tro Jeg Eye #5685 | FactionReward FactionReward e • QuestReward Woodsman's Vambraces #3948 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Alton_Daleson.lua#L55) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05381

**Bella Stremi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua)

NPC candidates 170150

**Inputs** · hail / wares / dark art / necromancer / cap / robe / sleeves / pants / shawl / bracer / sandals

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L3) Tis, pleasure, welcome, finest, check, faces · greeting · variable |
| event\_say · 4 | e.message:findi("wares") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L5) practitioner, interested, various, things, carry |
| event\_say · 6 | e.message:findi("dark art") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L7) Frantip, necromancer, accepted, rendered, services, happen |
| event\_say · 8 | e.message:findi("necromancer") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L9) Frantip, Which, necromancer, interested, sandals, sleeves, bracer · question |
| event\_say · 10 | e.message:findi("cap") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L11) pestilence, priceless, jewel, aged, book · request, trade |
| event\_say · 12 | e.message:findi("robe") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L13) pestilence, miniature, armband, fortune, meteor · request |
| event\_say · 14 | e.message:findi("sleeves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L15) pestilence, hailstone, petrified, crystal, glowing · request |
| event\_say · 16 | e.message:findi("pants") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L17) pestilence, divining, platinum, silver, symbol · request, trade |
| event\_say · 18 | e.message:findi("shawl") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L19) pestilence, shavings, ancient, wrought, fossil · request |
| event\_say · 20 | e.message:findi("bracer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L21) pestilence, ancient, granite, bracer, silver · request, trade |
| event\_say · 22 | e.message:findi("sandals") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L23) pestilence, blackened, ornament, sandals, sceptre · request |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L29) needed, reward, done · request, gratitude |
| event\_trade · 31 | Sky Jewel #4492 + Aged Gold Coin #4741 + Dark Gem #4742 + Priceless Book #4743 | FactionReward FactionReward e • QuestReward Cap of Pestilence #3723 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Meteor Jewel #4493 + Miniature Armband #4744 + Mark of Fortune #4745 + Sun Wraith Eye #4746 | FactionReward FactionReward e • QuestReward Robe of Pestilence #3724 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Astral Jewel #4494 + Petrified Totem #4748 + Frozen Hailstone #4749 + Glowing Crystal #4750 | FactionReward FactionReward e • QuestReward Sleeves of Pestilence #3725 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Sun Jewel #4488 + Divining Rod #4751 + Aged Platinum Symbol #4752 + Silver Sign #4753 | FactionReward FactionReward e • QuestReward Pants of Pestilence #3726 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Moon Jewel #4489 + Ancient Fossil #4771 + Wrought Iron Shavings #4772 | FactionReward FactionReward e • QuestReward Shawl of Pestilence #3727 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Star Jewel #4490 + Granite Idol #4773 + Ancient Silver Coin #4774 | FactionReward FactionReward e • QuestReward Bracer of Pestilence #3728 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 49 | Cloud Jewel #4491 + Blackened Ornament #4775 + Snake Scale Sceptre #4776 | FactionReward FactionReward e • QuestReward Sandals of Pestilence #3729 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bella_Stremi.lua#L57) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05382

**Bolli Hillfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua)

NPC candidates 170144

**Inputs** · hail / deal / armor / boots / bracer / tunic / greaves / coif / mantle / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L3) Bolli, stealthy, yourself, person, plenty, smirks · variable |
| event\_say · 4 | e.message:findi("deal") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L5) wantin', yerself, armor, fancy, rogue · variable |
| event\_say · 6 | e.message:findi("armor") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L7) Ill, Youll, Liteema, excellent, vambraces, greaves, partner, bracer · request |
| event\_say · 8 | e.message:findi("boots") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L9) Boots, Concealment, statuette, engraved, emerald, silence, gather · request |
| event\_say · 10 | e.message:findi("bracer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L11) Bracer, Concealment, statuette, engraved, cunning, diamond, gather · request |
| event\_say · 12 | e.message:findi("tunic") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L13) Tunic, Concealment, statuette, engraved, tethered, diamond, stealth · request |
| event\_say · 14 | e.message:findi("greaves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L15) Greaves, Concealment, statuette, burglary, engraved, figurine, gather · request |
| event\_say · 16 | e.message:findi("coif") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L17) Coif, Concealment, statuette, engraved, sapphire, thievery, astral · request |
| event\_say · 18 | e.message:findi("mantle") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L19) Mantle, Concealment, statuette, engraved, sapphire, forgery, gather · request |
| event\_say · 20 | e.message:findi("vambraces") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L21) Vambraces, Concealment, statuette, engraved, emerald, robbery, gather · request |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Meteor Jewel #4493 + Mark of Silence #5285 + Engraved Fire Emerald Statuette #5286 | FactionReward FactionReward e • QuestReward Boots of Concealment #3794 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Sky Jewel #4492 + Mark of Cunning #5283 + Engraved Black Diamond Statuette #5284 | FactionReward FactionReward e • QuestReward Bracer of Concealment #3793 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Sun Jewel #4488 + Mark of Stealth #5296 + Engraved Diamond Statuette #5273 + Tethered Leash #5274 | FactionReward FactionReward e • QuestReward Mail of Concealment #3789 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Star Jewel #4490 + Mark of Burglary #5278 + Engraved Ruby Statuette #5279 + Small Brass Figurine #5280 | FactionReward FactionReward e • QuestReward Greaves of Concealment #3791 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Astral Jewel #4494 + Mark of Thievery #5269 + Engraved Sapphire Statuette #5270 + Brass Linked Chain #5271 | FactionReward FactionReward e • QuestReward Coif of Concealment #3788 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Cloud Jewel #4491 + Mark of Forgery #5281 + Engraved Star Sapphire Statuette #5282 | FactionReward FactionReward e • QuestReward Mantle of Concealment #3792 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Moon Jewel #4489 + Mark of Robbery #5275 + Engraved Emerald Statuette #5276 + Half Melted Blade #5277 | FactionReward FactionReward e • QuestReward Vambraces of Concealment #3790 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Bolli_Hillfoot.lua#L55) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05383

**Brodlan Remdo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua)

NPC candidates 170137

**Inputs** · hail / fish / oddity / armor / trade / breastplate / vambraces / greaves / pauldrons / bracer / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L3) \[Fish\] · Jern's, Isle, Fish, operations, expertise, fishing, charge, area · greeting |
| event\_say · 4 | e.message:findi("fish") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L5) \[oddity\] · Sometimes, oddity, catch, fish |
| event\_say · 6 | e.message:findi("oddity") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L7) \[dark plate armor\] · ancient, filled, pulled, armor, chest |
| event\_say · 8 | e.message:findi("armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L9) \[trade\] · Looked, arrange, knight, armor, trade, dark |
| event\_say · 10 | e.message:findi("trade") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L11) \[helm / breastplate / vambraces / greaves / pauldrons / bracer / boots\] · Since, Trevor, Ask, breastplate, ourselves, pauldrons, vambraces, between |
| event\_say · 12 | e.message:findi("breastplate") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L13) breastplate, sculpture, darkened, delicate, knight's · request |
| event\_say · 14 | e.message:findi("vambraces") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L15) ornamental, vambraces, darkened, knight's, ancient · request |
| event\_say · 16 | e.message:findi("greaves") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L17) King's, Tome, darkened, knight's, polished, greaves, meteor · request |
| event\_say · 18 | e.message:findi("pauldrons") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L19) pauldrons, petrified, darkened, knight's, ancient · request |
| event\_say · 20 | e.message:findi("bracer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L21) intimidation, darkened, figurine, knight's, bracer · request |
| event\_say · 22 | e.message:findi("boots") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L23) darkened, knight's, talisman, fanged, horror · request |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L29) needed, reward, done · request, gratitude |
| event\_trade · 31 | Moon Jewel #4489 + Mark of Horror #5871 + Fanged Talisman #5872 | FactionReward FactionReward e • QuestReward Darkened Knight's Boots #3965 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Sun Jewel #4488 + Mark of Intimidation #5869 + Small Rough Marble Figurine #5870 | FactionReward FactionReward e • QuestReward Darkened Knight's Bracer #3964 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Cloud Jewel #4491 + Mark of Fear #5857 + Delicate Glass Sculpture #5860 + Painted Ornament #5859 | FactionReward FactionReward e • QuestReward Darkened Knight's Breastplate #3960 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Meteor Jewel #4493 + Mark of Dread #5864 + King's Tome #5865 + Polished Ivory Idol #5866 | FactionReward FactionReward e • QuestReward Darkened Knight's Greaves #3962 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Star Jewel #4490 + Mark of Shadows #5854 + Primitive Totem #5855 + Golden Spoon #5856 | FactionReward FactionReward e • QuestReward Darkened Knight's Helm #3959 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Star Jewel #4490 + Mark of Dark Fate #5873 + Crystalline Idol #5874 | FactionReward FactionReward e • QuestReward Darkened Knight's Mask #3966 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 49 | Astral Jewel #4494 + Mark of Hatred #5867 + Ancient Petrified Tulip #5868 | FactionReward FactionReward e • QuestReward Darkened Knight's Pauldrons #3963 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 52 | Sky Jewel #4492 + Mark of Terror #5861 + Runed Ornamental Mace #5862 + Ancient Tablet #5863 | FactionReward FactionReward e • QuestReward Darkened Knight's Vambraces #3961 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brodlan_Remdo.lua#L60) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05384

**Brolan Geppal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua)

NPC candidates 170051

**Inputs** · hail / armor / bard / cloak / gauntlets / girdle / gorget / mask / sword

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L3) friend, lovely, isn't · question |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L5) Shelia, asking, people, armor, bard, told · question |
| event\_say · 6 | e.message:findi("bard") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L7) \[mask / cloak / gauntlets / gorget / girdle / sword\] · gauntlets, girdle, gorget, cloak, sword |
| event\_say · 8 | e.message:findi("cloak") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L9) Astral, studded, gather, melody, porous, things · request |
| event\_say · 10 | e.message:findi("gauntlets") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L11) gauntlets, anthems, emerald, studded, gather · request |
| event\_say · 12 | e.message:findi("girdle") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L13) composition, peridot, studded, gather, girdle · request |
| event\_say · 14 | e.message:findi("gorget") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L15) studded, gather, gorget, psalms, things · request |
| event\_say · 16 | e.message:findi("mask") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L17) sapphire, studded, gather, meteor, things · request |
| event\_say · 18 | e.message:findi("sword") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L19) moonstone, studded, chants, gather, things · request |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Astral Jewel #4494 + Mark of Melody #5393 + Onyx Studded Medal #5394 + Porous Rock #5395 | FactionReward FactionReward e • QuestReward Bravado's Cape #3928 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Fire Emerald Studded Medal #5397 + Mark of Anthems #5396 + Sun Jewel #4488 | FactionReward FactionReward e • QuestReward Bravado's Gauntlets #3929 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Mark of Composition #5474 + Peridot Studded Medal #5475 + Seared Brand #5476 + Star Jewel #4490 | FactionReward FactionReward e • QuestReward Bravado's Girdle #3931 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Black Pearl Studded Medal #5399 + Mark of Psalms #5398 + Moon Jewel #4489 | FactionReward FactionReward e • QuestReward Bravado's Gorget #3930 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Mark of Tenor #5349 + Meteor Jewel #4493 + Star Sapphire Studded Medal #5354 | FactionReward FactionReward e • QuestReward Bravado's Mask #3910 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Cloud Jewel #4491 + Mark of Chants #5477 + Moonstone Studded Medal #5479 + Red Stone Idol #5478 | FactionReward FactionReward e • QuestReward Bravado's Blade #3932 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Brolan_Geppal.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05385

**Derron Gramjon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua)

NPC candidates 170126

**Inputs** · hail / cleric / armor / boots / bracer / breastplate / greaves / helm / pauldrons / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L3) Vornol's, Valana, piercing, anyone, better, course, except · conflict, question |
| event\_say · 4 | e.message:findi("cleric") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L5) thought, reward, armor, prove, holy · gratitude |
| event\_say · 6 | e.message:findi("armor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L7) Kayn, breastplate, pauldrons, vambraces, greaves, bracer |
| event\_say · 8 | e.message:findi("boots") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L9) bringing, sapphire, yourself, belief, etched |
| event\_say · 10 | e.message:findi("bracer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L11) bringing, yourself, bracer, etched, jewel |
| event\_say · 12 | e.message:findi("breastplate") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L13) breastplate, bringing, yourself, brazier, genuine |
| event\_say · 14 | e.message:findi("greaves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L15) bringing, yourself, greaves, lexicon, astral |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L17) statuette, bringing, yourself, remedy, cloud |
| event\_say · 18 | e.message:findi("pauldrons") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L19) wistfulness, decorative, pauldrons, bringing, yourself |
| event\_say · 20 | e.message:findi("vambraces") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L21) vambraces, bringing, restored, tapestry, yourself |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Star Jewel #4490 + Mark of Belief #4839 + Light Etched of Sapphire #4840 | FactionReward FactionReward e • QuestReward Boots of the Holy Rite #3742 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Light Etched Ruby #4838 + Mark of Truth #4829 + Moon Jewel #4489 | FactionReward FactionReward e • QuestReward Bracer of the Holy Rite #3741 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Brazier of Light #4798 + Genuine Leather Padding #4797 + Mark of Faith #4796 + Sky Jewel #4492 | FactionReward FactionReward e • QuestReward Breastplate of the Holy Rite #3737 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Astral Jewel #4494 + Candle of Rites #4818 + Lexicon of Omens #4810 + Mark of Purity #4809 | FactionReward FactionReward e • QuestReward Greaves of the Holy Rite #3739 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Cloud Jewel #4491 + Holy Statuette #4795 + Mark of Remedy #4793 + Vial of Holy Water #4794 | FactionReward FactionReward e • QuestReward Helm of the Holy Rite #3736 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Decorative Bracers of Wistfulnees #4820 + Mark of the Divine #4819 + Sun Jewel #4488 | FactionReward FactionReward e • QuestReward Pauldrons of the Holy Rite #3740 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Mark of the Holy #4799 + Meteor Jewel #4493 + Restored Tapestry #4808 + Tome of Deities #4800 | FactionReward FactionReward e • QuestReward Vambraces of the Holy Rite #3738 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Derron_Gramjon.lua#L55) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05386

**Edgar Lemoof** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua)

NPC candidates 170141

**Inputs** · hail / armor / druid / mask / cloak / gloves / talisman / belt / crook

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L3) Hiya, somethin, fishin' · question |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L5) Rilla, equipment, druid · question |
| event\_say · 6 | e.message:findi("druid") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L7) talisman, gloves, cloak, crook, belt · request |
| event\_say · 8 | e.message:findi("mask") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L9) blessed, etched, nature, storms, earth · request |
| event\_say · 10 | e.message:findi("cloak") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L11) blessed, peridot, etched, nature, tablet · request |
| event\_say · 12 | e.message:findi("gloves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L13) blossoms, blessed, etched, gloves, nature · request |
| event\_say · 14 | e.message:findi("talisman") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L15) talisman, blessed, etched, nature, earth · request |
| event\_say · 16 | e.message:findi("belt") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L17) ancient, blessed, etched, meteor, nature · request |
| event\_say · 18 | e.message:findi("crook") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L19) blessed, emerald, astral, etched, nautre · request |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Moon Jewel #4489 + Mark of Storms #5097 + Etched Fire Opal of Nature #5098 | FactionReward FactionReward e • QuestReward Earth Blessed Veil #3769 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Star Jewel #4490 + Mark of the Earth #5099 + Tablet of Wolves #5107 + Etched Peridot of Nature #6395 | FactionReward FactionReward e • QuestReward Earth Blessed Cape #3770 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Cloud Jewel #4491 + Mark of Blossoms #5108 + Etched Pearl of Nature #5109 | FactionReward FactionReward e • QuestReward Earth Blessed Gloves #3771 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Sky Jewel #4492 + Mark of Rain #5110 + Etched Opal of Nature #5116 | FactionReward FactionReward e • QuestReward Earth Blessed Talisman #3772 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Meteor Jewel #4493 + Mark of Flora #5117 + Etched Onyx of Nature #5118 + Ancient Writ of Nature #5119 | FactionReward FactionReward e • QuestReward Earth Blessed Belt #3773 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Astral Jewel #4494 + Mark of Fauna #5129 + Etched Fire Emerald of Nature #5190 + Vial of Moon Dew #5191 | FactionReward FactionReward e • QuestReward Earth Blessed Crook #3774 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Edgar_Lemoof.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05387

**Elisah Astari** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Elisah_Astari.lua)

NPC candidates 170168

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Elisah_Astari.lua#L3) important, bothered, mission, rude |
| event\_trade · 10 | Letter of Relief #29868 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Elisah_Astari.lua#L11) Yuka, Tergus, Raslin, Twilight, Sea, Scarlet, Desert, Sanctus, Seru, ordered, relieve, suppose, become, coming · question • Faction Eye of Seru #1485 10 • Faction Hand of Seru #1484 -1 • Faction Heart of Seru #1486 -1 • Faction Seru #1483 1 • Faction Haven Smugglers #1542 -1 • Faction Validus Custodus #1503 -1 • Faction Magus Conlegium #1504 -2 • unique\_spawn Tergus\_Raslin · 170002, 1, 0, 1859, 903, 55, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05388

**Ellen Daleson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua)

NPC candidates 170138

**Inputs** · hail / alton / ranger / armor / belt / cape / choker / gauntlets / mantle / mask

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L3) Alton, charge, docks, wife · greeting |
| event\_say · 4 | e.message:findi("alton") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L5) Jern's, Rest, Jern, grandaddy, husband, family, built, owner |
| event\_say · 6 | e.message:findi("ranger") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L7) \[Mantle / Mask / Cape / Guantlets / Choker / Belt\] · Woodsman's, Mantle, Mask, Cape, Guantlets, Choker, Belt, errands, done |
| event\_say · 8 | e.message:findi("armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L9) Alton's, granddaddy, ranger, armor, used, wear |
| event\_say · 10 | e.message:findi("belt") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L11) Woodsman's, Belt, environment, ancient, pointer, broken, blade · request, trade |
| event\_say · 12 | e.message:findi("cape") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L13) Woodsman's, Cape, creatures, statuette, wondrous, marble, jewel · request |
| event\_say · 14 | e.message:findi("choker") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L15) Woodsman's, Choker, ambidexterity, sculpture, ancient, astral, jewel · request |
| event\_say · 16 | e.message:findi("gauntlets") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L17) Woodsman's, Guantlets, tattered, animals, meteor, jewel, card · request |
| event\_say · 18 | e.message:findi("mantle") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L19) Woodsman's, Mantle, temporal, rivers, jewel, mark, sack · request |
| event\_say · 20 | e.message:findi("mask") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L21) Woodsman's, Mask, platinum, chain, cloud, jewel, stone · request, trade |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Broken Ancient Blade #5850 + Gold Pointer #5849 + Mark of the Environment #5848 + Moon Jewel #4489 | FactionReward FactionReward e • QuestReward Woodsman's Girdle #3957 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Marble Statuette #5844 + Mark of Creatures #5698 + Sky Jewel #4492 + Wondrous Stone #5699 | FactionReward FactionReward e • QuestReward Woodsman's Cape #3954 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Astral Jewel #4494 + Mark of Ambidexterity #5981 + Small Ancient Sculpture #5847 | FactionReward FactionReward e • QuestReward Woodsman's Gorget #3956 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Mark of Animals #5845 + Meteor Jewel #4493 + Tattered Old Card #5846 | FactionReward FactionReward e • QuestReward Woodsman's Gauntlets #3955 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Mark of Rivers #5690 + Sun Jewel #4488 + Temporal Sack #5691 | FactionReward FactionReward e • QuestReward Woodsman's Mantle #3950 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Cloud Jewel #4491 + Mark of Stone #5696 + Platinum Chain #5697 | FactionReward FactionReward e • QuestReward Woodsman's Mask #3953 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Ellen_Daleson.lua#L52) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05389

**Frantip Dalonus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua)

NPC candidates 170149

**Inputs** · hail / armor / necromancer / veil / cloak / gloves / choker / belt / staff

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L3) briefly, needin', smiles, goods, i've · greeting · variable |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L5) necromancer, happen, trying, armor, i've · question |
| event\_say · 6 | e.message:findi("necromancer") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L7) Which, choker, gloves, cloak, staff, belt · question |
| event\_say · 8 | e.message:findi("veil") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L9) pestilence, retrieve, brazier, jeweled, bronze |
| event\_say · 10 | e.message:findi("cloak") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L11) pestilence, hardened, retrieve, lantern, garnet |
| event\_say · 12 | e.message:findi("gloves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L13) pestilence, fragment, retrieve, antique, glowing |
| event\_say · 14 | e.message:findi("choker") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L15) Tzon, fluorescent, pestilence, retrieve, ancient, choker |
| event\_say · 16 | e.message:findi("belt") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L17) pestilence, ancestral, statuette, retrieve, jewel |
| event\_say · 18 | e.message:findi("staff") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L19) pestilence, mushrooms, cultured, retrieve, spirits |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Sky Jewel #4492 + Jeweled Rod #4777 + Bronze Brazier #4778 | FactionReward FactionReward e • QuestReward Veil of Pestilence #3730 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Meteor Jewel #4493 + Hardened Agate #4779 + Veiled Lantern #4781 + White Garnet #4782 | FactionReward FactionReward e • QuestReward Cape of Pestilence #3731 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Astral Jewel #4494 + Antique Lantern #4783 + Glowing Meteor Fragment #4784 | FactionReward FactionReward e • QuestReward Gloves of Pestilence #3732 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Sun Jewel #4488 + Ancient Relic of Tzon #4785 + Fluorescent Gem #4786 | FactionReward FactionReward e • QuestReward Choker of Pestilence #3733 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Moon Jewel #4489 + Ancestral Statuette #4787 + Dark Hued Wood #4788 + Ocher Gem #4789 | FactionReward FactionReward e • QuestReward Belt of Pestilence #3734 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Star Jewel #4490 + Cultured Spirits #4790 + Golden Mushrooms #4791 + Gem of Awe #4792 | FactionReward FactionReward e • QuestReward Staff of Pestilence #3735 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Frantip_Dalonus.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05390

**Galdara Swiftwind** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua)

NPC candidates 170129

**Inputs** · hail / armor / magician / sandals / mask / cloak / gloves / choker / belt / staff

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L3) Vornol's, apprentices, concerning, specialty, element, master |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L5) Vornol, magician, keeping, various, master, spoken · question |
| event\_say · 6 | e.message:findi("magician") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L7) sandals, choker, gloves, pieces, cloak |
| event\_say · 8 | e.message:findi("sandals") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L9) aeration, talisman, sandals, astral, jewel · request |
| event\_say · 10 | e.message:findi("mask") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L11) shadowed, talisman, earth, jewel, mask · request |
| event\_say · 12 | e.message:findi("cloak") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L13) marked, scroll, cloak, jewel, runed · request |
| event\_say · 14 | e.message:findi("gloves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L15) petrified, gloves, bones, earth, jewel · request |
| event\_say · 16 | e.message:findi("choker") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L17) flaming, candle, choker, cloud, fiery · request |
| event\_say · 18 | e.message:findi("belt") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L19) fastened, morning, etched, jewel, links · request |
| event\_say · 20 | e.message:findi("staff") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L21) etched, meteor, earth, jewel, staff |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Astral Jewel #4494 + Talisman of Wind #4586 + Mark of Aeration #4587 | FactionReward FactionReward e • QuestReward Sandals of Matter #3690 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Sun Jewel #4488 + Talisman of Earth #4588 + Sack of Shadowed Soil #4589 | FactionReward FactionReward e • QuestReward Veil of Matter #3691 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Moon Jewel #4489 + Water Idol #4597 + Water Marked Scroll #4598 + Runed Ring of Water #4599 | FactionReward FactionReward e • QuestReward Cloak of Matter #3692 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Star Jewel #4490 + Petrified Bones #4600 + Vial of Dark Earth #4601 | FactionReward FactionReward e • QuestReward Gloves of Matter #3693 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Cloud Jewel #4491 + Fiery Gourd #4602 + Flaming Candle #4603 | FactionReward FactionReward e • QuestReward Choker of Matter #3694 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Sky Jewel #4492 + Vial of the Morning Mist #4604 + Fastened Links #4828 + Water Etched Wand #4605 | FactionReward FactionReward e • QuestReward Belt of Matter #3695 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Meteor Jewel #4493 + Fire Etched Wand #4672 + Earth Etched Wand #4674 + Air Etched Wand #4673 | FactionReward FactionReward e • QuestReward Staff of Matter #3696 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Galdara_Swiftwind.lua#L55) pride · request · variable |
| FactionReward · - | — | Faction Vornol Transon #1547 5 |

## T05391

**Gazoon Noihzog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua)

NPC candidates 170133

**Inputs** · hail / island / blow stuff / wizard / armor / bracer / cap / pants / robe / sandals / shawl / sleeves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L3) astonishment, coming, didn't, invite, island · question |
| event\_say · 4 | e.message:findi("island") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L5) Katta, island, kicked, stuff, blow, hang |
| event\_say · 6 | e.message:findi("blow stuff") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L7) Yeah, interested, usually, fellow, wizard · question |
| event\_say · 8 | e.message:findi("wizard") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L9) wizardly, fingers, really, waggle, armor |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L11) Trizpo, sandals, sleeves, bracer, armor, buddy |
| event\_say · 12 | e.message:findi("bracer") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L13) applied, potency, bracer, cloud, fetch · request |
| event\_say · 14 | e.message:findi("cap") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L15) explosion, explosive, wizardry, meteor, fetch · request |
| event\_say · 16 | e.message:findi("pants") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L17) branch, energy, gilded, fetch, fiery · request |
| event\_say · 18 | e.message:findi("robe") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L19) sorcery, astral, fetch, globe, jewel · request |
| event\_say · 20 | e.message:findi("sandals") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L21) intensity, sandals, stained, fetch, jewel · request |
| event\_say · 22 | e.message:findi("shawl") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L23) fetch, force, jewel, shawl, mark · request |
| event\_say · 24 | e.message:findi("sleeves") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L25) implosion, sleeves, fetch, fiery, heart · request |
| event\_trade · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L31) needed, reward, done · request, gratitude |
| event\_trade · 33 | Book of Applied Magic #4724 + Cloud Jewel #4491 + Mark of Potency #4723 | FactionReward FactionReward e • QuestReward Bracer of Detonation #3715 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Book of Wizardry #4711 + Explosive Dust #4709 + Mark of Explosion #4710 + Meteor Jewel #4493 | FactionReward FactionReward e • QuestReward Cap of Detonation #3710 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Fiery Sand #4720 + Gilded Branch #4719 + Mark of Energy #4718 + Moon Jewel #4489 | FactionReward FactionReward e • QuestReward Pants of Detonation #3713 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Astral Jewel #4494 + Book of Sorcery #4713 + Globe of Power #4714 + Mark of Sorcery #4712 | FactionReward FactionReward e • QuestReward Robe of Detonation #3711 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Mark of Intensity #4725 + Sky Jewel #4492 + Sun Stained Steel Rod #4726 | FactionReward FactionReward e • QuestReward Sandals of Detonation #3716 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 48 | Mark of Force #4721 + Star Jewel #4490 + Tro Jeg Toes #4722 | FactionReward FactionReward e • QuestReward Shawl of Detonation #3714 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 51 | Fiery Heart #4717 + Grub Worm Guts #4716 + Mark of Implosion #4715 + Sun Jewel #4488 | FactionReward FactionReward e • QuestReward Sleeves of Detonation #3712 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Gazoon_Noihzog.lua#L59) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05392

**Hafron Jelnen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua)

NPC candidates 170128

**Inputs** · hail / armor / boots / bracer / coif / greaves / mail / pauldrons / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L3) Vornol's, apprentices, dealing, element, trained, expert · greeting |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L5) Sarah, pauldrons, vambraces, greaves, bracer, indeed |
| event\_say · 6 | e.message:findi("boots") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L7) augury, boots, fetch, hewed, jewel · request |
| event\_say · 8 | e.message:findi("bracer") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L9) bracer, spirit, fetch, jewel, mark · request |
| event\_say · 10 | e.message:findi("coif") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L11) ancient, spirits, fetish, tablet, fetch · request |
| event\_say · 12 | e.message:findi("greaves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L13) adorned, greaves, meteor, false, fetch · request |
| event\_say · 14 | e.message:findi("mail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L15) throwing, vision, bones, cloud, fetch · request |
| event\_say · 16 | e.message:findi("pauldrons") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L17) Genalan's, Chronicle, pauldrons, astral, spirit, fetch, jewel · request |
| event\_say · 18 | e.message:findi("vambraces") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L19) vambraces, polished, prophecy, anklet, fetish · request |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Moon Jewel #4489 + Mark of Seers #4936 + Hewed Augury Stone #4937 | FactionReward FactionReward e • QuestReward Augur's Boots #3755 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Sun Jewel #4488 + Mark of Souls #4934 + Spirit Gem #4935 | FactionReward FactionReward e • QuestReward Augur's Bracer #3754 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Star Jewel #4490 + Mark of Sight #4898 + Ancient Sun Fetish #4899 + Tablet of Spirits #4900 | FactionReward FactionReward e • QuestReward Augur's Coif #3749 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Meteor Jewel #4493 + Mark of Omens #4929 + Pouch of False Gems #4930 + Adorned Cap #4931 | FactionReward FactionReward e • QuestReward Augur's Greaves #3752 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Cloud Jewel #4491 + Mark of Vision #4908 + Writ of Safid #4909 + Throwing Bones #4910 | FactionReward FactionReward e • QuestReward Augur's Mail #3750 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Astral Jewel #4494 + Mark of Spirit #4932 + Genalan's Chronicle #4933 | FactionReward FactionReward e • QuestReward Augur's Mantle #3753 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Sky Jewel #4492 + Mark of Prophecy #4918 + Polished Stone Fetish #4927 + Woven Anklet #4928 | FactionReward FactionReward e • QuestReward Augur's Vambraces #3751 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Hafron_Jelnen.lua#L53) pride · request · variable |
| FactionReward · - | — | Faction Vornol Transon #1547 5 |

## T05393

**Herald Shelia Gransith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua)

NPC candidates 170134

**Inputs** · hail / songs / bard / armor / breastplate / vambraces / greaves / pauldrons / bracer / boots / helm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L3) Twilight, Sea, Katta, Castellum, entrance, docking, welcome, songs · greeting, question · variable |
| event\_say · 4 | e.message:findi("songs") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L5) happen, bard · question |
| event\_say · 6 | e.message:findi("bard") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L7) armor, earn · question |
| event\_say · 8 | e.message:findi("armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L9) \[helm / breastplate / vambraces / greaves / pauldrons / bracer / boots\] · Brolan, breastplate, pauldrons, vambraces, greaves, thought · directions |
| event\_say · 10 | e.message:findi("breastplate") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L11) breastplate, glorious, diamond, studded, astral · request |
| event\_say · 12 | e.message:findi("vambraces") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L13) entertainment, vambraces, sapphire, sleeves, studded · request |
| event\_say · 14 | e.message:findi("greaves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L15) crystal, emerald, greaves, studded, memory · request |
| event\_say · 16 | e.message:findi("pauldrons") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L17) pauldrons, mandolin, studded, jewel, medal · request |
| event\_say · 18 | e.message:findi("bracer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L19) studded, bracer, cloud, jewel, medal · request |
| event\_say · 20 | e.message:findi("boots") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L21) studded, poetry, boots, jewel, medal · request |
| event\_say · 22 | e.message:findi("helm") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L23) necklace, studded, meteor, rhythm, fancy · request |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L29) needed, reward, done · request, gratitude |
| event\_trade · 31 | Mark of Poetry #5347 + Sky Jewel #4492 + Star Ruby Studded Medal #5348 | FactionReward FactionReward e • QuestReward Bravado's Boots #3909 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Pearl Studded Medal #5346 + Mark of Song #5345 + Cloud Jewel #4491 | FactionReward FactionReward e • QuestReward Bravado's Bracer #3908 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Astral Jewel #4494 + Diamond Studded Medal #5335 + Glorious Flower #5336 + Mark of Music #5334 | FactionReward FactionReward e • QuestReward Bravado's Breastplate #3898 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Emerald Studded Medal #5341 + Mark of the Drum #5340 + Memory Crystal #5342 + Moon Jewel #4489 | FactionReward FactionReward e • QuestReward Bravado's Greaves #3900 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Mark of the Mandolin #5343 + Opal Studded Medal #5344 + Star Jewel #4490 | FactionReward FactionReward e • QuestReward Bravado's Pauldrons #3907 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Mark of Entertainment #5337 + Sapphire Studded Medal #5338 + Sun Jewel #4488 + Velvet Sleeves #5339 | FactionReward FactionReward e • QuestReward Bravado's Vambraces #3899 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 49 | Fancy Necklace #5330 + Mark of Rhythm #5328 + Meteor Jewel #4493 + Ruby Studded Medal #5329 | FactionReward FactionReward e • QuestReward Bravado's Helm #3897 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Herald_Shelia_Gransith.lua#L57) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05394

**Jalor Housip** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jalor_Housip.lua)

NPC candidates 170055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jalor_Housip.lua#L3) magician, friend, spells · greeting |

## T05395

**Jilan Tollun** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua)

NPC candidates 170148

**Inputs** · hail / armor / beastlord / belt / cape / claw / glove / talisman / veil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L3) alone, leave, peace, quiet · greeting, standing |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L5) beastlord, worthy, amben, came, told · standing, question |
| event\_say · 6 | e.message:findi("beastlord") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L7) talisman, gloves, armor, claws, belt |
| event\_say · 8 | e.message:findi("belt") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L9) wrappings, embedded, figurine, ancient, jewel · request |
| event\_say · 10 | e.message:findi("cape") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L11) iridescent, embedded, figurine, crystal, panther · request |
| event\_say · 12 | e.message:findi("claw") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L13) adamantium, embedded, figurine, bestial, roaring · request |
| event\_say · 14 | e.message:findi("glove") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L15) alligator, electrum, embedded, figurine, gloves · request |
| event\_say · 16 | e.message:findi("talisman") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L17) embedded, figurine, talisman, silver, cloud · request, trade |
| event\_say · 18 | e.message:findi("veil") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L19) embedded, figurine, wooden, jewel, tiger · request |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Sky Jewel #4492 + Embedded Steel Figurine #5949 + Mark of the Wolf #5948 + Ancient Wrappings #5950 | FactionReward FactionReward e • QuestReward Feral Belt #3996 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Moon Jewel #4489 + Mark of the Panther #5941 + Iridescent Crystal #5942 + Embedded Bronze Figurine #5943 | FactionReward FactionReward e • QuestReward Feral Cape #3993 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Meteor Jewel #4493 + Mark of the Bestial #5951 + Embedded Admantium Figurine #5952 + Roaring Idol #5953 | FactionReward FactionReward e • QuestReward Feral Claws #3997 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Star Jewel #4490 + Mark of the Alligator #5944 + Embedded Electrum Figurine #5945 | FactionReward FactionReward e • QuestReward Feral Gloves #3994 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Cloud Jewel #4491 + Mark of the Shark #5946 + Embedded Silver Figurine #5947 | FactionReward FactionReward e • QuestReward Feral Talisman #3995 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Sun Jewel #4488 + Mark of the Tiger #5939 + Embedded Wooden Figurine #5940 | FactionReward FactionReward e • QuestReward Feral Veil #3992 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Jilan_Tollun.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05396

**Lara Trueseer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua)

NPC candidates 170146

**Inputs** · hail / vision / help / enchanter / cap / robe / sleeves / pants / shawl / bracer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L3) grimaces, visions, strong, hurt, pain |
| event\_say · 4 | e.message:findi("vision") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L5) getting, unknown, visions, places, random |
| event\_say · 6 | e.message:findi("help") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L7) enchanters, enchanter, pieces, reward, thanks · gratitude, question |
| event\_say · 8 | e.message:findi("enchanter") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L9) Xavier, sleeves, bracer, friend, armor, pants |
| event\_say · 10 | e.message:findi("cap") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L11) enchantment, astral, beauty, flower, golden |
| event\_say · 12 | e.message:findi("robe") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L13) inspiration, enraptured, affection, jewel, book |
| event\_say · 14 | e.message:findi("sleeves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L15) truncated, reality, sleeves, jewel, prose |
| event\_say · 16 | e.message:findi("pants") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L17) adamantium, pristine, shik-nar, passion, claws |
| event\_say · 18 | e.message:findi("shawl") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L19) understanding, emerald, cloud, jewel, shawl |
| event\_say · 20 | e.message:findi("bracer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L21) elegance, sapphire, bracer, jewel, hope |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Astral Jewel #4494 + Golden Flower #4675 + Grail of Enchantment #4676 + Mark of Beauty #4677 | QuestReward Cap of Enrapturement #3697 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Sun Jewel #4488 + Eye of the Enraptured #4678 + Mark of Affection #4679 + Book of Inspiration #4680 | QuestReward Robe of Enrapturement #3698 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Moon Jewel #4489 + Page of Prose #4681 + Mark of Reality #4682 + Truncated Ring #4683 | QuestReward Sleeves of Enrapturement #3699 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Star Jewel #4490 + Mark of Passion #4684 + Adamantium Quill #4685 + Pristine Shik-Nar Claws #4686 | QuestReward Pants of Enrapturement #3700 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Cloud Jewel #4491 + Mark of Understanding #4687 + Hope Emerald #4688 | QuestReward Shawl of Enrapturement #3701 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Sky Jewel #4492 + Mark of Elegance #4689 + Hope Sapphire #4690 | QuestReward Bracer of Enrapturement #3702 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Lara_Trueseer.lua#L46) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05397

**Latrag Darkaxe** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua)

NPC candidates 170143

**Inputs** · hail / retiring / knight / paladin / armor / breastplate / vambrace / greaves / pauldrons / bracer / helm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L3) Har, Brewmaster, Latrag, resounding, retiring, belch, lets, nuff |
| event\_say · 4 | e.message:findi("retiring") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L5) Brell, concentrate, devotion, knight, goin', holy |
| event\_say · 6 | e.message:findi("knight") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L7) Brell, paladin, yerself, thar · question · variable |
| event\_say · 8 | e.message:findi("paladin") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L9) That's, interested, armor |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L11) Yar, Trallen, breastplate, pauldrons, vambraces, greaves, warrior |
| event\_say · 12 | e.message:findi("breastplate") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L13) breastplate, courage, jagged, marble, gotta · request |
| event\_say · 14 | e.message:findi("vambrace") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L15) righteousness, vambraces, pristine, cloud, ebony · request |
| event\_say · 16 | e.message:findi("greaves") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L17) sunflower, weathered, bravery, greaves, bundle · request |
| event\_say · 18 | e.message:findi("pauldrons") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L19) pauldrons, daring, meteor, gotta, jewel · request |
| event\_say · 20 | e.message:findi("bracer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L21) reliance, blessed, astral, bracer, gotta · request |
| event\_say · 22 | e.message:findi("helm") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L23) withered, branch, gotta, jewel, pearl · request |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L29) needed, reward, done · request, gratitude |
| event\_trade · 31 | Astral Jewel #4494 + Mark of Reliance #5902 + Blessed Water #5903 | FactionReward FactionReward e • QuestReward Blessed Knight's Bracer #3977 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Star Jewel #4490 + Mark of Courage #5891 + White Marble Bowl #5892 + Jagged Reed #5893 | FactionReward FactionReward e • QuestReward Blessed Knight's Breastplate #3973 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Sky Jewel #4492 + Mark of Bravery #5897 + Sunflower Fruit #5898 + Weathered Bundle of Wood #5899 | FactionReward FactionReward e • QuestReward Blessed Knight's Greaves #3975 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Moon Jewel #4489 + Mark of Valor #5888 + Withered Branch #5889 + Pale Pearl #5890 | FactionReward FactionReward e • QuestReward Blessed Knight's Helm #3972 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Meteor Jewel #4493 + Mark of Daring #5900 + Life Gem #5901 | FactionReward FactionReward e • QuestReward Blessed Knight's Pauldrons #3976 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Cloud Jewel #4491 + Mark of Righteousness #5894 + Runic Card #5895 + Pristine Ebony Idol #5896 | FactionReward FactionReward e • QuestReward Blessed Knight's Vambraces #3974 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Latrag_Darkaxe.lua#L54) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05398

**Legionnaire Allise** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua)

NPC candidates 170131

**Inputs** · hail / armor / monk / veil / cloak / hand wraps / choker / belt / bo stick

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L3) stoutly, stands, post |
| event\_say · 4 | e.message:findi("armor") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L5) Valana, smiles, monk, sent · question · variable |
| event\_say · 6 | e.message:findi("monk") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L7) choker, pieces, cloak, stick, wraps |
| event\_say · 8 | e.message:findi("veil") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L9) discipline, retrieve, receive, scales, jewel |
| event\_say · 10 | e.message:findi("cloak") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L11) longevity, retrieve, scorched, training, receive |
| event\_say · 12 | e.message:findi("hand wraps") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L13) retrieve, receive, golden, jewel, wraps |
| event\_say · 14 | e.message:findi("choker") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L15) aggression, retrieve, receive, choker, bones |
| event\_say · 16 | e.message:findi("belt") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L17) protector, retrieve, sapphire, defense, receive |
| event\_say · 18 | e.message:findi("bo stick") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L19) embedded, retrieve, receive, dragon, gilded |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Sun Jewel #4488 + Mark of Discipline #5254 + Oiled Scales #5255 | FactionReward FactionReward e • QuestReward Steel Threaded Veil #3782 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Moon Jewel #4489 + Mark of Training #5256 + Scorched Idol #5257 + Gem of Longevity #5258 | FactionReward FactionReward e • QuestReward Steel Threaded Cloak #3783 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Star Jewel #4490 + Mark of Rank #5259 + Golden Gem #5260 | FactionReward FactionReward e • QuestReward Steel Threaded Hand Wraps #3784 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Cloud Jewel #4491 + Mark of Aggression #5261 + Sun Fiend Bones #5262 | FactionReward FactionReward e • QuestReward Steel Threaded Choker #3785 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Sky Jewel #4492 + Mark of Defense #5263 + Protector Gem #5264 + Indigo Sapphire #5266 | FactionReward FactionReward e • QuestReward Steel Threaded Belt #3786 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Meteor Jewel #4493 + Mark of the Dragon #5265 + Embedded Gravel Tablet #5267 + Gilded Wrist Chain #5268 | FactionReward FactionReward e • QuestReward Steel Tipped Bo Stick #3787 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Allise.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Vornol Transon #1547 5 |

## T05399

**Legionnaire Eandalion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua)

NPC candidates 170135

**Inputs** · hail / armor / cloak / gauntlets / girdle / gorget / mask / sword

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L3) Salutations, Katta · question |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L5) Frank, gauntlets, soldier's, wearing, girdle, gorget · request, standing |
| event\_say · 6 | e.message:findi("cloak") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L7) twilight, meteor, scales, cloak, glory |
| event\_say · 8 | e.message:findi("gauntlets") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L9) opposition, gauntlets, astral, quartz, jewel |
| event\_say · 10 | e.message:findi("girdle") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L11) contention, scorched, girdle, jewel, stick |
| event\_say · 12 | e.message:findi("gorget") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L13) gorget, jewel, pride, dust, mark |
| event\_say · 14 | e.message:findi("mask") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L15) defiance, scarlet, jewel, mark, mask |
| event\_say · 16 | e.message:findi("sword") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L17) warfare, powder, jewel, sword, fire |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L23) needed, reward, done · request, gratitude |
| event\_trade · 25 | Meteor Jewel #4493 + Mark of Glory #5530 + Ring of Wit #5584 + Twilight Fish Scales #5585 | FactionReward FactionReward e • QuestReward Soldier's Cloak #3941 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Astral Jewel #4494 + Mark of Opposition #5586 + Hope Quartz #5587 | FactionReward FactionReward e • QuestReward Soldier's Gauntlets #3942 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Moon Jewel #4489 + Mark of Contention #5590 + Fire Scorched Stick #5591 + Hope Star Ruby #5592 | FactionReward FactionReward e • QuestReward Soldier's Girdle #3944 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Sun Jewel #4488 + Mark of Pride #5588 + Star Dust #5589 | FactionReward FactionReward e • QuestReward Soldier's Gorget #3943 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Sky Jewel #4492 + Mark of Defiance #5528 + Bag of Scarlet Sand #5529 | FactionReward FactionReward e • QuestReward Soldier's Mask #3940 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Star Jewel #4490 + Mark of Warfare #5668 + Hope Fire Opal #5669 + Fire Powder #5677 | FactionReward FactionReward e • QuestReward Soldier's Long Sword #3945 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Eandalion.lua#L48) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05400

**Legionnaire Frankulus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua)

NPC candidates 170136

**Inputs** · hail / armor / boots / bracer / breastplate / greaves / helm / pauldrons / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L3) Another, Katta, Castellum, traveler, careful, looks, sighs, city · warning |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L5) Eandalion, breastplate, pauldrons, soldier's, vambraces, greaves |
| event\_say · 6 | e.message:findi("boots") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L7) martial, boots, cloud, jewel, hope · request |
| event\_say · 8 | e.message:findi("bracer") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L9) bracer, jewel, siege, blue, mark · request |
| event\_say · 10 | e.message:findi("breastplate") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L11) breastplate, weathered, meteor, jewel, dawn · request |
| event\_say · 12 | e.message:findi("greaves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L13) fragment, archery, greaves, golden, meteor · request |
| event\_say · 14 | e.message:findi("helm") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L15) petrified, blossom, battle, jewel, fire · request |
| event\_say · 16 | e.message:findi("pauldrons") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L17) swordsmanship, pauldrons, blossom, jewel, water · request |
| event\_say · 18 | e.message:findi("vambraces") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L19) vambraces, scorched, astral, sponge, jewel · request |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Cloud Jewel #4491 + Mark of the Martial #5496 + Hope Ruby #5497 | FactionReward FactionReward e • QuestReward Soldier's Boots #3939 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Star Jewel #4490 + Mark of the Siege #5494 + Blue Egg #5495 | FactionReward FactionReward e • QuestReward Soldier's Bracer #3938 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Meteor Jewel #4493 + Mark of War #5483 + Weathered Yew Wand #5484 + Dew of Dawn #5485 | FactionReward FactionReward e • QuestReward Soldier's Breastplate #3934 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Sun Jewel #4488 + Mark of Archery #5489 + Golden Torch #5490 + Small Meteor Fragment #5491 | FactionReward FactionReward e • QuestReward Soldier's Greaves #3936 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Sky Jewel #4492 + Mark of Battle #5480 + Petrified Toes #5481 + Fire Blossom #5482 | FactionReward FactionReward e • QuestReward Soldier's Helm #3933 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Moon Jewel #4489 + Mark of Swordsmanship #5492 + Water Blossom #5493 | FactionReward FactionReward e • QuestReward Soldier's Pauldrons #3937 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Astral Jewel #4494 + Mark of Arms #5486 + Small Sponge #5487 + Scorched Rock #5488 | FactionReward FactionReward e • QuestReward Soldier's Vambraces #3935 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Frankulus.lua#L53) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05401

**Legionnaire Halle** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Halle.lua)

NPC candidates 170000

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \< 5 → e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Halle.lua#L4) reaches, coughs, times |
| event\_say · 2>5 | player:GetFaction(NPC) \< 5 → e.message:findi("help") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Halle.lua#L6) Magistrate, Phenic, Halle, unfinished, business, reaches, someone, behind · directions, standing • SummonCursorItem Water-stained note #18330 • depop\_with\_timer |
| event\_say · 10 | otherwise | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Halle.lua#L11) Validus, Custodus, information, considers, trusted, member, moment |

## T05402

**Legionnaire Kayn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua)

NPC candidates 170132

**Inputs** · hail / armor / cleric / cloak / gauntlets / girdle / hammer / mask / talisman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L3) danger, stands, watch · warning |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L5) Derron, Except, Donal, Wise, couldn't, mightier, speaking, cleric, course · directions, question |
| event\_say · 6 | e.message:findi("cleric") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L7) gauntlets, talisman, holdin', girdle, hammer |
| event\_say · 8 | e.message:findi("cloak") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L9) statuette, credence, polished, etched, cloak · request |
| event\_say · 10 | e.message:findi("gauntlets") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L11) gauntlets, etched, meteor, jewel, light · request |
| event\_say · 12 | e.message:findi("girdle") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L13) diamond, etched, girdle, grace, jewel · request |
| event\_say · 14 | e.message:findi("hammer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L15) salvation, distance, emerald, etched, hammer · request |
| event\_say · 16 | e.message:findi("mask") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L17) etched, cloud, jewel, light, hope · request |
| event\_say · 18 | e.message:findi("talisman") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L19) affirmation, talisman, peridot, astral, etched · request |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Sky Jewel #4492 + Mark of Credence #4850 + Light Etched Fire Opal #4858 + Polished Stone Statuette #4859 | FactionReward FactionReward e • QuestReward Cloak of the Holy Rite #3744 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Meteor Jewel #4493 + Mark of Piety #4860 + Light Etched Opal #4868 | FactionReward FactionReward e • QuestReward Gauntlets of the Holy Rite #3745 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Sun Jewel #4488 + Mark of Grace #4878 + Light Etched Diamond #4879 + Dark Eyed Iris #4880 | FactionReward FactionReward e • QuestReward Girdle of the Holy Rite #3747 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Moon Jewel #4489 + Mark of Salvation #4888 + Light Etched Emerald #4889 + Writ of Distance #4890 | FactionReward FactionReward e • QuestReward Grand Hammer of the Holy Rite #3748 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Cloud Jewel #4491 + Mark of Hope #4848 + Lite Etched Star Ruby #4849 | FactionReward FactionReward e • QuestReward Mask of the Holy Rite #3743 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Astral Jewel #4494 + Mark of Affirmation #4869 + Light Etched Peridot #4870 | FactionReward FactionReward e • QuestReward Talisman of the Holy Rite #3746 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Legionnaire_Kayn.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Vornol Transon #1547 5 |

## T05403

**Liteema Agner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua)

NPC candidates 170140

**Inputs** · hail / armor / rogue / mask / cloak / gauntlets / gorget / waistband / dirk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L3) Hiya, fishing, smiles, looks, love · question |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L5) Tolli, didn't, armor, rogue, sent |
| event\_say · 6 | e.message:findi("rogue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L7) gauntlets, waistband, gorget, cloak, isn't |
| event\_say · 8 | e.message:findi("mask") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L9) concealment, statuette, engraved, astral, deceit |
| event\_say · 10 | e.message:findi("cloak") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L11) concealment, statuette, engraved, gemstone, polished |
| event\_say · 12 | e.message:findi("gauntlets") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L13) concealment, deception, gauntlets, statuette, engraved · trade |
| event\_say · 14 | e.message:findi("gorget") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L15) concealment, statuette, engraved, trickery, gorget |
| event\_say · 16 | e.message:findi("waistband") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L17) concealment, statuette, waistband, engraved, platinum · trade |
| event\_say · 18 | e.message:findi("dirk") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L19) concealment, statuette, engraved, mithril, dread |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Astral Jewel #4494 + Mark of Deceit #5287 + Engraved Fire Opal Statuette #5288 | FactionReward FactionReward e • QuestReward Mask of Concealment #3795 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Sun Jewel #4488 + Mark of Secrecy #5289 + Engraved Ivory Statuette #5290 + Polished Gemstone #5291 | FactionReward FactionReward e • QuestReward Cloak of Concealment #3796 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Moon Jewel #4489 + Mark of Deception #5292 + Engraved Gold Statuette #5293 | FactionReward FactionReward e • QuestReward Gauntlets of Concealment #3797 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Star Jewel #4490 + Mark of Trickery #5294 + Engraved Wooden Statuette #5295 | FactionReward FactionReward e • QuestReward Gorget of Concealment #3798 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Cloud Jewel #4491 + Mark of Silence #5285 + Engraved Platinum Statuette #5297 + True Silver Needle #5298 | FactionReward FactionReward e • QuestReward Girdle of Concealment #3799 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Sky Jewel #4492 + Mark of Greed #5299 + Engraved Mithril Statuette #5326 + Dread Hilt #5327 | FactionReward FactionReward e • QuestReward Dirk of Concealment #3800 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Liteema_Agner.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05404

**Rilla Quickeyes** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua)

NPC candidates 170142

**Inputs** · hail / to do / armor / druid / cap / tunic / sleeves / leggings / mantle / bracer / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L3) boring, soooo, wish |
| event\_say · 4 | e.message:findi("to do") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L5) materials, armor |
| event\_say · 6 | e.message:findi("armor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L7) armor, druid · question |
| event\_say · 8 | e.message:findi("druid") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L9) Edgar, leggings, sleeves, bracer, mantle, armor |
| event\_say · 10 | e.message:findi("cap") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L11) bracelet, blessed, braided, earth, jewel |
| event\_say · 12 | e.message:findi("tunic") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L13) blessed, growth, nature, primal, earth |
| event\_say · 14 | e.message:findi("sleeves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L15) vitality, blessed, diamond, sleeves, etched |
| event\_say · 16 | e.message:findi("leggings") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L17) leggings, purified, blessed, emerald, etched |
| event\_say · 18 | e.message:findi("mantle") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L19) regeneration, sapphire, blessed, etched, mantle |
| event\_say · 20 | e.message:findi("bracer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L21) blessed, astral, bracer, etched, growth |
| event\_say · 22 | e.message:findi("boots") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L23) blessed, weather, etched, nature, boots |
| event\_trade · 30 | Moon Jewel #4489 + Mark of the Wild #4961 + Braided Vine Bracelet #4962 + Aged Dark Wood Shaft #4992 | FactionReward FactionReward e • QuestReward Earth Blessed Cap #3762 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Star Jewel #4490 + Mark of Nature #4993 + Primal Earth Rune #4994 + Growth Stone #4995 | FactionReward FactionReward e • QuestReward Earth Blessed Tunic #3763 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Cloud Jewel #4491 + Mark of Vitality #4996 + Etched Diamond of Nature #4997 + Storm Filled Vial #4998 | FactionReward FactionReward e • QuestReward Earth Blessed Sleeves #3764 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Sky Jewel #4492 + Mark of Life #4999 + Etched Emerald of Nature #5000 + Sack of Purified Soil #5068 | FactionReward FactionReward e • QuestReward Earth Blessed Leggings #3765 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Meteor Jewel #4493 + Mark of Regeneration #5069 + Etched Sapphire of Nature #5079 | FactionReward FactionReward e • QuestReward Earth Blessed Mantle #3766 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Astral Jewel #4494 + Mark of Growth #5089 + Etched Ruby of Nature #5094 | FactionReward FactionReward e • QuestReward Earth Blessed Bracer #3767 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 48 | Sun Jewel #4488 + Mark of Weather #5095 + Etched Star Ruby of Nature #5096 | FactionReward FactionReward e • QuestReward Earth Blessed Boots #3768 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Rilla_Quickeyes.lua#L56) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05405

**Sarah Jelnen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua)

NPC candidates 170127

**Inputs** · hail / armor / shaman / cloak / gauntlets / girdle / mask / spear / talisman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L3) Nice, Vornol's, apprentices, pleasantly, specialty, element, meeting |
| event\_say · 4 | e.message:findi("armor") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L5) Hafron, Hadon, bittersweet, remembering, forgotten, wistfully, closes · question |
| event\_say · 6 | e.message:findi("shaman") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L7) Aye, gauntlets, communes, talisman, spirits, girdle |
| event\_say · 8 | e.message:findi("cloak") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L9) rockhopper, avatar's, auspice, fetish, spirit |
| event\_say · 10 | e.message:findi("gauntlets") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L11) gauntlets, guidance, vitality, jewel, mark |
| event\_say · 12 | e.message:findi("girdle") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L13) astral, augury, crutch, girdle, jewel |
| event\_say · 14 | e.message:findi("mask") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L15) fetish, oracle, jewel, aged, bone |
| event\_say · 16 | e.message:findi("spear") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L17) premonition, darkened, oracle, jewel, shaft |
| event\_say · 18 | e.message:findi("talisman") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L19) ornament, talisman, marked, meteor, spirit |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Cloud Jewel #4491 + Mark of Auspice #4940 + Avatar's Tome #4949 + Rockhopper Spirit Fetish #4950 | FactionReward FactionReward e • QuestReward Augur's Cloak #3757 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Sky Jewel #4492 + Mark of Guidance #4951 + Vitality Gem #4952 | FactionReward FactionReward e • QuestReward Augur's Gauntlets #3758 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Astral Jewel #4494 + Mark of Augury #4955 + Aged Runic Crutch #4956 + Lined Towel #4957 | FactionReward FactionReward e • QuestReward Augur's Waistband #3760 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Star Jewel #4490 + Mark of the Oracle #4938 + Aged Bone Fetish #4939 | FactionReward FactionReward e • QuestReward Augur's Mask #3756 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Sun Jewel #4488 + Darkened Shaft #4959 + Oracle's Orb #4960 + Mark of Premonition #4958 | FactionReward FactionReward e • QuestReward Augur's Spear #3761 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Meteor Jewel #4493 + Mark of Rage #4953 + Spirit Marked Ornament #4954 | FactionReward FactionReward e • QuestReward Augur's Talisman #3759 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Sarah_Jelnen.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Vornol Transon #1547 5 |

## T05406

**Tamben Prinon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua)

NPC candidates 170147

**Inputs** · hail / tale / continue / cap / tunic / sleeves / leggings / mantle / bracer / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L3) adventurer, examining, looks, head, hear |
| event\_say · 4 | e.message:findi("tale") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L5) Years, Jilan, mountains, traveling, continue, implored, injured · question |
| event\_say · 6 | e.message:findi("continue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L7) Beastlord, assistance, required, wearing, saying, worthy · request, standing, question |
| event\_say · 8 | e.message:findi("cap") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L9) embedded, figurine, frosted, spirits, copper · request, trade |
| event\_say · 10 | e.message:findi("tunic") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L11) bracelet, embedded, figurine, mithril, spirits · request, trade |
| event\_say · 12 | e.message:findi("sleeves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L13) embedded, figurine, furrowed, carving, sleeves · request |
| event\_say · 14 | e.message:findi("leggings") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L15) moonstone, embedded, figurine, leggings, natural · request |
| event\_say · 16 | e.message:findi("mantle") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L17) wilderness, embedded, figurine, platinum, gather · request, trade |
| event\_say · 18 | e.message:findi("bracer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L19) embedded, figurine, training, animal, bracer · request |
| event\_say · 20 | e.message:findi("boots") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L21) embedded, figurine, mastery, astral, gather · request, trade |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Sun Jewel #4488 + Mark of Feral Spirits #5921 + Embedded Copper Figurine #5927 + Frosted Stone #5928 | FactionReward FactionReward e • QuestReward Feral Cap #3985 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Moon Jewel #4489 + Mark of Animal Spirits #5929 + Silver Gilded Bracelet #5922 + Embedded Mithril Figurine #5923 | FactionReward FactionReward e • QuestReward Feral Tunic #3986 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Star Jewel #4490 + Embedded Clay Figurine #5925 + Mark of Wild Spirits #5924 + Furrowed Carving #5926 | FactionReward FactionReward e • QuestReward Feral Sleeves #3987 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Cloud Jewel #4491 + Mark of Natural Spirits #5930 + Embedded Stone Figurine #5931 + Blue Moonstone #5932 | FactionReward FactionReward e • QuestReward Feral Leggings #3988 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Sky Jewel #4492 + Mark of Wilderness #5933 + Embedded Platinum Figurine #5934 | FactionReward FactionReward e • QuestReward Feral Mantle #3989 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Meteor Jewel #4493 + Mark of Animal Training #5935 + Embedded Brass Figurine #5936 | FactionReward FactionReward e • QuestReward Feral Bracer #3990 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Astral Jewel #4494 + Mark of Beast Mastery #5937 + Embedded Gold Figurine #5938 | FactionReward FactionReward e • QuestReward Feral Boots #3991 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tamben_Prinon.lua#L55) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05407

**Tergus Raslin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tergus_Raslin.lua)

NPC candidates 170002

**Inputs** · hail / work

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tergus_Raslin.lua#L3) \[work\] · Sanctus, Seru, immediately, notice, alone, leave, speak · directions, standing |
| event\_say · 4 | e.message:findi("work") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Tergus_Raslin.lua#L5) Argh, screams, torment, attack, bursts, reveal · standing, conflict • attack player.Name |

## T05408

**Trallen Grimhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua)

NPC candidates 170108

**Inputs** · hail / boots / armor / paladin / mask / cloak / gauntlets / gorget / girdle / sword

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L3) Don't, Latrag, brewin', listen, found, he'll, best · greeting · variable |
| event\_say · 4 | e.message:findi("boots") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L5) destiny, fleshy, boots, gonna, jewel |
| event\_say · 6 | e.message:findi("armor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L7) Latrag, paladin, friend, armor, goin', isn't · question |
| event\_say · 8 | e.message:findi("paladin") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L9) Which, gauntlets, course, girdle, gorget, wasn't · question · variable |
| event\_say · 10 | e.message:findi("mask") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L11) crystallized, blessings, gonna, jewel, mark |
| event\_say · 12 | e.message:findi("cloak") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L13) steadfast, lexicon, cloak, glade, gonna |
| event\_say · 14 | e.message:findi("gauntlets") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L15) gauntlets, naturally, formed, quartz, cloud |
| event\_say · 16 | e.message:findi("gorget") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L17) gallantry, gorget, marked, gonna, jewel |
| event\_say · 18 | e.message:findi("girdle") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L19) lexicon, girdle, meteor, dread, gonna |
| event\_say · 20 | e.message:findi("sword") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L21) sculpture, hardened, astral, gonna, jewel |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Sun Jewel #4488 + Mark of Destiny #5904 + Fleshy Vine #5905 | FactionReward FactionReward e • QuestReward Blessed Knight's Boots #3978 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Star Jewel #4490 + Mark of the Steadfast #5908 + Lexicon of the Sun #5909 + Glade Dew #5910 | FactionReward FactionReward e • QuestReward Blessed Knight's Cloak #3980 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Cloud Jewel #4491 + Mark of Honor #5911 + Naturally Formed Quartz #5912 | FactionReward FactionReward e • QuestReward Blessed Knight's Gauntlets #3981 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Meteor Jewel #4493 + Mark of Heart #5915 + Lexicon of the Moon #5916 + Dread Leech Eye #5917 | FactionReward FactionReward e • QuestReward Blessed Knight's Girdle #3983 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Sky Jewel #4492 + Mark of Gallantry #5913 + Lunar Marked Stone #5914 | FactionReward FactionReward e • QuestReward Blessed Knight's Gorget #3982 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Moon Jewel #4489 + Mark of Blessings #5906 + Crystallized Dew #5907 | FactionReward FactionReward e • QuestReward Blessed Knight's Mask #3979 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Astral Jewel #4494 + Mark of the Noble #5918 + Hardened Clay Sculpture #5919 + Runic Ear Plug #5920 | FactionReward FactionReward e • QuestReward Blessed Knight's Defender #3984 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trallen_Grimhammer.lua#L55) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05409

**Trevor Nalinson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua)

NPC candidates 170139

**Inputs** · hail / armor / trade / cloak / gauntlets / girdle / mace

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L3) Can't, Leave, working, busy · standing, question |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L5) Bah, Brodlan, Anyway, opening, better, knight, armor, looks |
| event\_say · 6 | e.message:findi("trade") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L7) gauntlets, girdle, gorget, cloak, piece |
| event\_say · 8 | e.message:findi("cloak") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L9) darkened, knight's, brazier, chilled, twisted · request |
| event\_say · 10 | e.message:findi("gauntlets") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L11) gauntlets, darkened, knight's, fright, silver · request, trade |
| event\_say · 12 | e.message:findi("girdle") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L13) darkened, knight's, astral, etched, gilded · request |
| event\_say · 14 | e.message:findi("girdle") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L15) darkened, darkness, brazier, knigh's, gorget · request |
| event\_say · 16 | e.message:findi("mace") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L17) darkened, knight's, circlet, heating, beaded · request |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L23) needed, reward, done · request, gratitude |
| event\_trade · 25 | Cloud Jewel #4491 + Mark of Twisted Souls #5875 + Chilled Brazier #5876 + Gem of Blue Skies #5877 | FactionReward FactionReward e • QuestReward Darkened Knight's Cloak #3967 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Meteor Jewel #4493 + Mark of Darkness #5880 + Rune Stone Brazier #5881 | FactionReward FactionReward e • QuestReward Darkened Knight's Gorget #3969 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Sky Jewel #4492 + Mark of Fright #5878 + True Silver Idol #5879 | FactionReward FactionReward e • QuestReward Darkened Knight's Gauntlets #3968 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Astral Jewel #4494 + Mark of Gloom #5882 + Gilded Beads #5883 + Etched Tablet #5884 | FactionReward FactionReward e • QuestReward Darkened Knight's Girdle #3970 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Sun Jewel #4488 + Mark of Night #5885 + Beaded Circlet #5886 + Heating Stone #5887 | FactionReward FactionReward e • QuestReward Darkened Knight's Mace #3971 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trevor_Nalinson.lua#L45) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

## T05410

**Trizpo Tobbnokcog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua)

NPC candidates 170130

**Inputs** · hail / armor / wizard / mask / cloak / gloves / choker / belt / staff

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L3) Vornol's, apprentices, specialize, element, earth, four · question |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L5) Gazoon, Yep, waggler, finger, island, wizard, you've · question |
| event\_say · 6 | e.message:findi("wizard") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L7) Wonderful, probably, wanting, choker, gloves, cloak |
| event\_say · 8 | e.message:findi("mask") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L9) potential, meteor, tipped, jewel, iron |
| event\_say · 10 | e.message:findi("cloak") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L11) firewater, astral, nectar, temper, cloak |
| event\_say · 12 | e.message:findi("gloves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L13) solutions, gloves, jewel, book, mark |
| event\_say · 14 | e.message:findi("choker") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L15) destruction, mastery, choker, jewel, stick |
| event\_say · 16 | e.message:findi("belt") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L17) thaumaturgy, magnifying, energy, jewel, small |
| event\_say · 18 | e.message:findi("staff") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L19) detonation, glasses, opaque, cloud, jewel |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Loop of Energy #4736 + Mark of Thaumaturgy #4735 + Small Magnifying Lens #4738 + Star Jewel #4490 | FactionReward FactionReward e • QuestReward Belt of Detonation #3721 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Mark of Destruction #4734 + Moon Jewel #4489 + Stick of Mastery #4737 | FactionReward FactionReward e • QuestReward Choker of Detonation #3720 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Astral Jewel #4494 + Iced Nectar #4731 + Mark of Temper #4729 + Vial of Firewater #4730 | FactionReward FactionReward e • QuestReward Cloak of Detonation #3718 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Book of Solutions #4733 + Mark of Might #4732 + Sun Jewel #4488 | FactionReward FactionReward e • QuestReward Gloves of Detonation #3719 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Cloud Jewel #4491 + Mark of Detonation #4739 + Opaque Glasses #4740 + Pyro Wand #5973 | FactionReward FactionReward e • QuestReward Staff of Detonation #3722 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Iron Tipped Wand #4728 + Mark of Potential #4727 + Meteor Jewel #4493 | FactionReward FactionReward e • QuestReward Veil of Detonation #3717 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Trizpo_Tobbnokcog.lua#L50) pride · request · variable |
| FactionReward · - | — | Faction Vornol Transon #1547 5 |

## T05411

**Valana Broms** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua)

NPC candidates 170125

**Inputs** · hail / armor / headband / gi / arm wraps / leggings / shawl / wrist wraps / sandals

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L3) Valana, studies, brings, moment, speaks, speak · greeting, question |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L5) Allise, headband, leggings, sandals, friend, reward · gratitude |
| event\_say · 6 | e.message:findi("headband") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L7) headband, retrieve, oblong, jewel, peace |
| event\_say · 8 | e.message:findi("gi") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L9) tranquility, sharpened, retrieve, shavings, etched |
| event\_say · 10 | e.message:findi("arm wraps") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L11) retrieve, circlet, harmony, beaded, spring |
| event\_say · 12 | e.message:findi("leggings") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L13) Ralcom's, Writ, meditation, leggings, ointment, retrieve, cloud |
| event\_say · 14 | e.message:findi("shawl") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L15) figurine, retrieve, pewter, jewel, shawl |
| event\_say · 16 | e.message:findi("wrist wraps") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L17) retrieve, coiled, meteor, jewel, steel |
| event\_say · 18 | e.message:findi("sandals") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L19) retrieve, sandals, astral, spirit, jewel |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L25) needed, reward, done · request, gratitude |
| event\_trade · 27 | Great Gem #5194 + Mark of Peace #5192 + Oblong Clay Bowl #5193 + Sun Jewel #4488 | FactionReward FactionReward e • QuestReward Steel Threaded Headband #3775 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Etched Steel Shavings #5197 + Mark of Tranquility #5195 + Moon Jewel #4489 + Sharpened Rockhopper Claws #5196 | FactionReward FactionReward e • QuestReward Steel Threaded Gi #3776 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Fresh Spring Water #5244 + Mark of Harmony #5198 + Star Jewel #4490 + Triple Beaded Circlet #5199 | FactionReward FactionReward e • QuestReward Steel Threaded Arm Wraps #3777 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Cloud Jewel #4491 + Jar of Ointment #5247 + Mark of Meditation #5245 + Ralcom's Writ #5246 | FactionReward FactionReward e • QuestReward Steel Threaded Pants #3778 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Mark of Unity #5248 + Pewter Figurine #5249 + Sky Jewel #4492 | FactionReward FactionReward e • QuestReward Steel Threaded Shawl #3779 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Coiled Steel Wire #5251 + Mark of True Self #5250 + Meteor Jewel #4493 | FactionReward FactionReward e • QuestReward Steel Threaded Wrist Wraps #3780 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Astral Jewel #4494 + Mark of Form #5252 + Spire Spirit Dust #5253 | FactionReward FactionReward e • QuestReward Steel Threaded Sandals #3781 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Valana_Broms.lua#L53) pride · request · variable |
| FactionReward · - | — | Faction Vornol Transon #1547 5 |

## T05412

**Vornol Transon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua)

NPC candidates 170124

**Inputs** · hail / magician / cap / robe / sleeves / pants / shawl / bracer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L3) Vornol, distance, summoner, staring, welcome, friend · greeting |
| event\_say · 4 | e.message:findi("magician") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L5) Most, Galdara, apprentice, excellent, errands, sleeves, bracer |
| event\_say · 6 | e.message:findi("cap") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L7) marked, scroll, jewel, runed, fire · request |
| event\_say · 8 | e.message:findi("robe") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L9) purified, jewel, water, fire, moon · request |
| event\_say · 10 | e.message:findi("sleeves") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L11) sleeves, marked, scroll, jewel, runed · request |
| event\_say · 12 | e.message:findi("pants") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L13) marked, scroll, cloud, earth, jewel · request |
| event\_say · 14 | e.message:findi("shawl") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L15) purified, talisman, burning, earth, jewel · request |
| event\_say · 16 | e.message:findi("bracer") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L17) moisture, talisman, bracer, meteor, waters · request |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L23) needed, reward, done · request, gratitude |
| event\_trade · 25 | Sun Jewel #4488 + Fire Idol #4495 + Fire Marked Scroll #4496 + Runed Ring of Fire #4497 | FactionReward FactionReward e • QuestReward Cap of Matter #3684 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Moon Jewel #4489 + Vial of Purified Fire #4498 + Vial of Purified Water #4499 + Vial of Purified Air #4506 | FactionReward FactionReward e • QuestReward Robe of Matter #3685 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Star Jewel #4490 + Air Idol #4507 + Air Marked Scroll #4508 + Runed Ring of Air #4509 | FactionReward FactionReward e • QuestReward Sleeves of Matter #3686 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Cloud Jewel #4491 + Earth Idol #4510 + Earth Marked Scroll #4511 + Runed Ring of Earth #4512 | FactionReward FactionReward e • QuestReward Pants of Matter #3687 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Sky Jewel #4492 + Talisman of Burning Earth #4513 + Vial of Purified Earth #4514 | FactionReward FactionReward e • QuestReward Shawl of Matter #3688 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Meteor Jewel #4493 + Talisman of Moisture #4584 + Vial of Aqua Waters #4585 | FactionReward FactionReward e • QuestReward Bracer of Matter #3689 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Vornol_Transon.lua#L48) pride · request · variable |
| FactionReward · - | — | Faction Vornol Transon #1547 5 |

## T05413

**Xavier Sendorn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua)

NPC candidates 170145

**Inputs** · hail / armor / enchanter / sandals / mask / cloak / gloves / choker / belt / staff

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L3) nods · variable |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L5) Lara, enchanter, decided, visions, happen, reward · gratitude, question |
| event\_say · 6 | e.message:findi("enchanter") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L7) sandals, choker, gloves, cloak, staff |
| event\_say · 8 | e.message:findi("sandals") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L9) refinement, sandals, meteor, jewel, hope |
| event\_say · 10 | e.message:findi("mask") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L11) astral, charm, jewel, pearl, hope |
| event\_say · 12 | e.message:findi("cloak") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L13) tarnished, diamond, desire, nugget, silver · trade |
| event\_say · 14 | e.message:findi("gloves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L15) intellect, tarnished, gloves, nugget, jewel · trade |
| event\_say · 16 | e.message:findi("choker") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L17) tarnished, platinum, thought, choker, nugget · trade |
| event\_say · 18 | e.message:findi("belt") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L19) friendship, tarnished, bracelet, electrum, nugget |
| event\_say · 20 | e.message:findi("staff") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L21) enchanted, crystal, bundle, shadow, jewel |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L27) needed, reward, done · request, gratitude |
| event\_trade · 29 | Meteor Jewel #4493 + Mark of Refinement #4691 + Hope Onyx #4692 | FactionReward FactionReward e • QuestReward Sandals of Enrapturement #3703 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Astral Jewel #4494 + Mark of Charm #4693 + Hope Pearl #4694 | FactionReward FactionReward e • QuestReward Veil of Enrapturement #3704 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Sun Jewel #4488 + Mark of Desire #4695 + Hope Diamond #4696 + Tarnished Silver Nugget #4697 | FactionReward FactionReward e • QuestReward Cape of Enrapturement #3705 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Moon Jewel #4489 + Mark of Intellect #4698 + Tarnished Gold Nugget #4699 | FactionReward FactionReward e • QuestReward Gloves of Enrapturement #3706 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Star Jewel #4490 + Mark of Thought #4701 + Tarnished Platinum Nugget #4702 | FactionReward FactionReward e • QuestReward Choker of Enrapturement #3707 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Cloud Jewel #4491 + Mark of Reason #4703 + Tarnished Electrum Nugget #4704 + Bracelet of Friendship #4705 | FactionReward FactionReward e • QuestReward Belt of Enrapturement #3708 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Sky Jewel #4492 + Mark of Mind #4706 + Enchanted Bundle of Wood #4707 + Shadowed Crystal #4708 | FactionReward FactionReward e • QuestReward Staff of Enrapturement #3709 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionReward · - | — | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/twilight/Xavier_Sendorn.lua#L55) pride · request · variable |
| FactionReward · - | — | Faction Katta Castellum Citizens #1502 5 |
| FactionReward · - | — | Faction Validus Custodus #1503 1 |
| FactionReward · - | — | Faction Magus Conlegium #1504 1 |
| FactionReward · - | — | Faction Citizens of Seru #1499 -2 |
| FactionReward · - | — | Faction Seru #1483 -1 |
| FactionReward · - | — | Faction Shoulders of Seru #1487 -1 |

