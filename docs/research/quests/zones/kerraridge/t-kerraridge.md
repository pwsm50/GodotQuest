# Kerra Isle · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a banished kerran](#t02249) · [Allix](#t02232) · [Erfer Longclaw](#t02233) · [Errrak Thickshank](#t02234) · [Falthrik Lothoro](#t02235) · [Feren](#t02236) · [Feskr Drinkmaker](#t02237) · [Graalf Sharpclaw](#t02238) · [Iffrir Soulcaller](#t02239) · [kerran tseq](#t02250) · [Kirran Mirrah](#t02240) · [Marl Kastane](#t02241) · [Melixis](#t02242) · [Raarrk](#t02243) · [Roary Fishpouncer](#t02244) · [Shazda Asad](#t02245) · [Thalith Mamluk](#t02246) · [Urkath Greyface](#t02247) · [Wislen Mamluk](#t02248)

## T02249

**a banished kerran** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/a_banished_kerran.lua)

NPC candidates 74040

**Inputs** · hail / thipt / puab

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/a_banished_kerran.lua#L3) Rrrrrr, Away, punishment, frrrom, death, prrrr, isle · standing, conflict |
| event\_say · 4 | e.message:findi("thipt") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/a_banished_kerran.lua#L5) Clawknight, Thipt, Ashen, Prrr, Together, Separated, Prr, recoverrry, goblins', remains, unable, wished · directions, conflict |
| event\_say · 6 | e.message:findi("puab") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/a_banished_kerran.lua#L7) Prrr, Master, Puab, Show, prrroof · question |
| event\_trade · 14 | Puab's Token #12369 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/a_banished_kerran.lua#L15) \[remains of Thipt\] · Ashen, Order, Prrr, Combine, Thipt, redemption, expecting, remains, native, rejoin · request • QuestReward a box with pawprints #17985 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Box of Cat Bones #12371 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/a_banished_kerran.lua#L18) Prrr, Ashen, Puab, Farrrwell, parchment, serrrved, tattered, brother, message · request, gratitude • QuestReward a pawprint #12370 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02232

**Allix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Allix.lua)

NPC candidates 74073

**Inputs** · hail / mighty warrior / one thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Allix.lua#L4) \[mighty warrior\] · Rrraaarrr, furless, warrior, mighty, study · greeting, question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("mighty warrior") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Allix.lua#L6) \[one thing\] · Errr, Allix, Pasdar, training, missing, nervous, warrior, become |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("one thing") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Allix.lua#L8) Allix, Ajrah, Powerful, Pasdar, Leaf, Someday, East, Karana, plain's, hold's, keep's, mighty, strong · directions |
| event\_say · 10 | otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Allix.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= -500 and Ajrah Leaf #6349 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Allix.lua#L19) Ajrah, Raaarrr, Leaf, Allix, treasured, destined, mighty, unsure, saiar · request, gratitude • Faction Kerra Isle #382 4 • QuestReward Erudehide Tunic #1120 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02233

**Erfer Longclaw** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Erfer_Longclaw.lua)

NPC candidates 74024

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Erfer_Longclaw.lua#L3) Erfer, Erfer's, drinks, leave, duty · trade, standing |

## T02234

**Errrak Thickshank** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Errrak_Thickshank.lua)

NPC candidates 74055

**Inputs** · Hail / cannot help / talisman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Errrak_Thickshank.lua#L4) \[cannot help\] · Graalf, furless, waste, lies, sick, talk · question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("cannot help") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Errrak_Thickshank.lua#L6) \[talismans\] · Graalf, talismans, sickness, shamans, ward |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("talisman") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Errrak_Thickshank.lua#L8) Errr, antidote, tiger's, tigerrr, village, aviaks · question |
| event\_say · 10 | otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Errrak_Thickshank.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= -500 and Giant Snake Fang #7005 + Aviak Charm #13737 + Tiger Skin #13762 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Errrak_Thickshank.lua#L19) Graalf, Errrak, wandering, talisman, believe, bought, shaman · request, gratitude • Faction Kerra Isle #382 5 • QuestReward Bone Talisman #10139 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02235

**Falthrik Lothoro** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua)

NPC candidates 74030

**Inputs** · hail / stories / listen / history / legends / golden time / united / destroyed / old customs and tradition / males / place

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L4) \[stories / listen\] · Grrrreetings, Falthrik, Seat, traveler, yourself, stories, listen, tells |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("stories") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L6) Falthrik, Years, Falthrik's, knowledge, powerful, teaching, weakened, amusing |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("listen") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L8) \[history\] · Rrrrr, Falthrik, Most, Kerrans, translate, history, present, stories, common |
| event\_say · 2>9 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("history") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L10) \[legends\] · Kejaan, Wherever, beginning, remembers, legends, lineage, stories · question |
| event\_say · 2>11 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("legends") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L12) \[golden time\] · Kejaan, Odus, Kerrans, Together, companions, splintered, journeyed, knowledge, fighting |
| event\_say · 2>13 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("golden time") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L14) \[united\] · Rrrrr, Kejaan, Kerran, Made, civilization, companions, splintered, strength, golden |
| event\_say · 2>15 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("united") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L16) \[destroyed\] · Kerrans, Elves, Kerra, Erudites, achievements, eventually, destroyed, hundreds, dwarves |
| event\_say · 2>17 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("destroyed") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L18) \[old customs and traditions\] · Destroyed, Tried, Kerran, Cities, Kerrans, Erudites, Poets, traditions, continued, children, warriors, writings · directions, standing |
| event\_say · 2>19 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("old customs and tradition") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L20) \[males\] · Kerran, Kerrans, protectors, worshipped, greatest, organize, stronger |
| event\_say · 2>21 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("males") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L22) \[place\] · Male, Kerran, Females, Kerrans, understand, quicker, smaller, female, guards |
| event\_say · 2>23 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("place") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L24) Young, Old, Males, Kerra, Females, Rrrrr, tradespeople, teaching, leaders, shamans, spirits |
| event\_say · 26 | otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Falthrik_Lothoro.lua#L27) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T02236

**Feren** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feren.lua)

NPC candidates 74028

**Inputs** · Hail / what fish / what razortooth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("Hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feren.lua#L6) \[fish\] · Rarr, Feren, catches, fisher, means, fish |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("what fish") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feren.lua#L8) \[Razortooth\] · Tasty, Feren, Kerran, Rrrrr, Razortooth, catches, always, bother, fishes, though |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("what razortooth") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feren.lua#L10) Rrrrrr, Razortooth, Feren's, Feren, Maybe, possessions, dangerous, grateful, forever, months · request |
| event\_say · 12 | otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feren.lua#L13) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 20 | player:GetFactionValue(NPC) \>= -500 and Razor Tooth #6348 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feren.lua#L21) Rarr, Feren, Razortooth, possession, grateful, haunted · request • Faction Kerra Isle #382 10 • QuestReward Kerran Fishingpole #1062 · XP 500 · coin 0c 0s 0g 2p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02237

**Feskr Drinkmaker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feskr_Drinkmaker.lua)

NPC candidates 74058

**Inputs** · Hail / what problem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feskr_Drinkmaker.lua#L4) \[problem\] · Erh, Feskr, problem, leave · standing, question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("what problem") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feskr_Drinkmaker.lua#L6) Orrderrr, Feskr, Tunare's, Finest, Rrrr, thunderhoof, backpack, handmade, mushroom, rrequest · request, trade, question |
| event\_say · 8 | otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feskr_Drinkmaker.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 16 | player:GetFactionValue(NPC) \>= -500 and Tunare's Finest #12360 + Thunderhoof Mushroom #14914 + Tea Leaves #14915 + Hand Made Backpack #17969 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Feskr_Drinkmaker.lua#L17) Ahhh, Kerrans, Maybe · request • Faction Kerra Isle #382 5 • QuestReward Rough Leather Sack #17032 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02238

**Graalf Sharpclaw** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Graalf_Sharpclaw.lua)

NPC candidates 74057

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Graalf_Sharpclaw.lua#L3) Rrrrrrrr |

## T02239

**Iffrir Soulcaller** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Iffrir_Soulcaller.lua)

NPC candidates 74023

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Iffrir_Soulcaller.lua#L3) Hrrrm, Iffrir, permitted, priestess, selling, village, drinks |

## T02250

**kerran tseq** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/kerran_tseq.lua)

NPC candidates 74004, 74119

**Inputs** · hail / toy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/kerran_tseq.lua#L4) \[toy\] · Errr, funny, smell · request, question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("toy") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/kerran_tseq.lua#L6) Gnome, person, short · request, conflict |
| event\_say · 8 | otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/kerran_tseq.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 16 | player:GetFactionValue(NPC) \>= -500 and Gnome Tinkered Toy #6344 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/kerran_tseq.lua#L17) Rreeee, Shiny, anymore, play • Faction Kerra Isle #382 4 • QuestReward Kerran Toy #13748 · XP 0 · coin 0c 0s 0g 0p |

## T02240

**Kirran Mirrah** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Kirran_Mirrah.lua)

NPC candidates 74000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A Smelly Sealed Bag #9968 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Kirran_Mirrah.lua#L5) Ahhhhhhhh, Die, believe, heretic, can't, evil · conflict • attack player.Name • QuestReward Karran's Head #9967 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02241

**Marl Kastane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua)

NPC candidates 74001

**Inputs** · Hail / will of Innoruuk / prophecy / Lhranc / one / curse / prediction / secret plan / complete the ritual

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L8) Begone, require, things · standing |
| event\_say · 9 | e.message:findi("will of Innoruuk") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L10) generations, creation, prophecy, revealed, friend |
| event\_say · 11>12 | e.message:findi("prophecy") → charfaction \>= -77 and qglobals\["Marl"\] ~= nil | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L13) Ages, Glohnor, Lightbringer, Lhranc, Prince, Hate, Kyrenna, Freeport, destruction, discovered, priestess, attacked, brothers · request, standing |
| event\_say · 11>14 | e.message:findi("prophecy") → charfaction \>= -83 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L15) Instead, Paineel, apologies, essential, family's, thoughts, already · request, directions · variable • SummonCursorItem Seal of Kastane #14375 |
| event\_say · 18>19 | e.message:findi("Lhranc") → charfaction \>= -77 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L20) Lhranc, Reports, Eventually, incoherently, depression, forgotten, merchants, muttering |
| event\_say · 22>23 | e.message:findi("one") → charfaction \>= -77 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L24) Innoruuk, Lhranc, Freeport, Kyrenna, Waiting, Glohnor, shadowknight, sufficiently, kidnapping, abilities, obsession · hunt |
| event\_say · 26>27 | e.message:findi("curse") → charfaction \>= -77 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L28) Glohnor, Lightbringer, Lhranc, Kyrenna, Innoruuk, contemptible, transformed, discovered, prediction, centuries |
| event\_say · 30>31 | e.message:findi("prediction") → charfaction \>= -77 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L32) Kyrenna, Lhranc, Glohnor, Together, Norrath, Glohnor's, generations, responsible, discovered, ancestors, construct · hunt, standing · variable |
| event\_say · 34>35 | e.message:findi("secret plan") → charfaction \>= -77 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L36) Kyrenna, Judging, dedication, discovered, brother's, complete, powerful |
| event\_say · 38>39 | e.message:findi("complete the ritual") → charfaction \>= -77 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L40) creating, innocent, choice, shroud, blood · directions, conflict |
| event\_trade · 49 | Note to Marl #14376 | [L50 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L50) Goodness, Hate, fulfilled, obscurity, powerless, prophecy, servants • Faction Truespirit #404 3 • set\_global "Marl", "1", 1, "F" |
| event\_trade · 53 | Blood of Kyrenna #14381 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L54) mummified, wrappings, destroy, glohnor, raised · request, hunt, directions • Faction Truespirit #404 5 • QuestReward Dark Shroud #14377 • delete\_global "Marl" • depop\_with\_timer |
| event\_trade · 59>60 | charfaction \>= -72 → Glohnor wrappings #14379 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Marl_Kastane.lua#L61) You've, Although, accomplishments, fashioned, gratitude, possibly, efforts · gratitude • Faction Truespirit #404 5 • QuestReward Will of Innoruuk #14370 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02242

**Melixis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua)

NPC candidates 74076

**Inputs** · hail / shiny tings / dull ring / kinda shiny ring / really shiny ring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3>4 | eq.is\_the\_ruins\_of\_kunark\_enabled() → player:GetFactionValue(NPC) \>= -500 → e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L5) \[shiny tings\] · Melixis, Rrrr, Feel, thrrrough, brrrowse, melixis', warrres, welcome · directions, greeting |
| event\_say · 2>3>6 | eq.is\_the\_ruins\_of\_kunark\_enabled() → player:GetFactionValue(NPC) \>= -500 → e.message:findi("shiny tings") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L7) \[dull ring / kinda shiny ring / really shiny ring\] · Melixis, Odus, Maybe, Rrrr, melixis', travels, really, kinda, shiny · directions, question |
| event\_say · 2>3>8 | eq.is\_the\_ruins\_of\_kunark\_enabled() → player:GetFactionValue(NPC) \>= -500 → e.message:findi("dull ring") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L9) Melixis, Rarr, bracket, brrring, mildew, ting · question |
| event\_say · 2>3>10 | eq.is\_the\_ruins\_of\_kunark\_enabled() → player:GetFactionValue(NPC) \>= -500 → e.message:findi("kinda shiny ring") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L11) Hmm, Hamed, Rrrrr, Melixis, brring, faerix, potion, spores, forrr · request |
| event\_say · 2>3>12 | eq.is\_the\_ruins\_of\_kunark\_enabled() → player:GetFactionValue(NPC) \>= -500 → e.message:findi("really shiny ring") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L13) Melixis, degenerated, really, gives, shiny, ring · directions |
| event\_say · 2>15 | eq.is\_the\_ruins\_of\_kunark\_enabled() → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= -500 and Guk Bracket Mildew #14042 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L25) thanks, dull, ring, rrrr · gratitude • QuestReward Copper Ring #13733 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | player:GetFactionValue(NPC) \>= -500 and Faerix Spores #14043 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L28) Melixis, Hamed, pleased, thanks, kinda, shiny, ring · gratitude • QuestReward Silver Ring #13731 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= -500 and Degenerated Guk Weed #14044 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Melixis.lua#L31) Rarr, furless, really, shiny, done, ring • QuestReward Gold Ring #13732 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02243

**Raarrk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Raarrk.lua)

NPC candidates 74070

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Raarrk.lua#L3) Rrrrr, Raarrk, drinks, happy, sell · trade, question |

## T02244

**Roary Fishpouncer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Roary_Fishpouncer.lua)

NPC candidates 74069

**Inputs** · Hail / rrrare fish

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Roary_Fishpouncer.lua#L3) \[rrrare fish\] · Rrrr, Perrrhaps, demonstrate, prrreparing, specialty, catching, rrrare · request, question |
| event\_say · 4 | e.message:findi("rrrare fish") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Roary_Fishpouncer.lua#L5) Rrrr, Unforrrtunately, Nektulos, prrreparrred, delectable, surrrvives, darkwater, fisherman |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Roary_Fishpouncer.lua#L11) Rrrrr, prrrepare, frrresh, spear, both, fish |
| event\_trade · 13 | Raw Darkwater Piranha #12318 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Roary_Fishpouncer.lua#L14) Rrrr, Ourrr, fisherrrman, alrrrready, prrrepared, waterrring, rrreapply • Faction Kerra Isle #382 20 • QuestReward Kerran Fishing Spear #7027 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Kerran Fishing Spear #7027 + Fresh Fish #13019 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Roary_Fishpouncer.lua#L18) Rrrr, deepwater, fishing, frrresh, presume, special · question • QuestReward Kerran Fishing Spear #7027 · XP 0 · coin 0c 0s 0g 0p |

## T02245

**Shazda Asad** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Shazda_Asad.lua)

NPC candidates 74032

**Inputs** · hail / sejah

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Shazda_Asad.lua#L4) \[Sejah\] · Rrrr, Asad, Shazda, Kerran, Sejah, Erudites, fighting, heritage, soldiers, ensure, safety |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("sejah") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Shazda_Asad.lua#L6) Toxxulia, Forest, Erudite, constantly, emissaries, matriarchs, territory, devotion · request |
| event\_say · 8 | otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Shazda_Asad.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 15 | player:GetFactionValue(NPC) \>= -500 and Emissary Head #12319 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Shazda_Asad.lua#L16) Excellent, Sentinel, Creot, willingness, murderous, sentries, dispose, enemies · request • Faction Kerra Isle #382 20 • QuestReward Kejaar Totem #10343 · XP 5000 · coin 0c 6s 0g 0p |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= -500 and Sentinel Creot's Head #12438 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Shazda_Asad.lua#L20) Kerran, Sejah, Wear, defeated, devotion, greatest, station, threats · greeting • Faction Kerra Isle #382 55 • QuestReward Sejah Ghulam Bracer #3147 · XP 6500 · coin 0c 0s 0g 5p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02246

**Thalith Mamluk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Thalith_Mamluk.lua)

NPC candidates 74074

**Inputs** · Hail / rats

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Thalith_Mamluk.lua#L4) \[rrrats\] · Wha, Rarrrr, Thalith, concentrate, botherring, rrrats, water, fish · standing, question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("rats") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Thalith_Mamluk.lua#L6) Rats, Small, Errr, Maybe, Sharptooth, position, baddest, beasts, little, brown · request, hunt, standing, question |
| event\_say · 8 | otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Thalith_Mamluk.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 16 | player:GetFactionValue(NPC) \>= -500 and Sharp Tooth #6347 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Thalith_Mamluk.lua#L17) Errr, Thalith, thanks, charm, years, i've, it's · request, hunt, gratitude, question • Faction Kerra Isle #382 2 • QuestReward Fishbone Necklace #1061 · XP 18000 · coin 0c 0s 0g 0p |

## T02247

**Urkath Greyface** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Urkath_Greyface.lua)

NPC candidates 74022

**Inputs** · hail / wish

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "wish", 3000000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Urkath_Greyface.lua#L6) \[wish\] · Errrrrmf, Urrkath, wish · question |
| event\_say · 10>11 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Urkath_Greyface.lua#L12) Errr, Urrrkath, furrrless, person, type · greeting, question |
| event\_say · 10>13 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("wish") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Urkath_Greyface.lua#L14) Wish, Urrkath, Urrkaath, disappointment, beautiful, sylvani, forest, kerran · question |
| event\_say · 16 | otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Urkath_Greyface.lua#L17) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= -500 and Sylvani Leaf #1155 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Urkath_Greyface.lua#L25) Errr, Rrrrrr, Urrkath, furrrless, silvani, means, kind, leaf · request, question • Faction Kerra Isle #382 5 • QuestReward Worn Leather Shoulderpads #2045 · XP 500 · coin 0c 0s 0g 0p |

## T02248

**Wislen Mamluk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Wislen_Mamluk.lua)

NPC candidates 74005

**Inputs** · hail / fish

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Wislen_Mamluk.lua#L4) \[fish\] · Wislen, Leave, fishies, bother, trying, alone, fish · standing, question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -500 → e.message:findi("fish") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Wislen_Mamluk.lua#L6) Fish, Wislen, Mamluk, Kerran, provide, warrior, fisher, happy, helps |
| event\_say · 8 | otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kerraridge/Wislen_Mamluk.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

