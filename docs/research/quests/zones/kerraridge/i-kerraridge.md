# Kerra Isle · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a banished Kerran](#i03620) · [Allix](#i03606) · [Errrak Thickshank](#i03607) · [Falthrik Lothoro](#i03608) · [Feren](#i03609) · [Feskr Drinkmaker](#i03610) · [Iffrir Soulcaller](#i03611) · [kerran tseq](#i03621) · [Kirran Mirrah](#i03612) · [Marl Kastane](#i03613) · [Melixis](#i03614) · [Roary Fishpouncer](#i03615) · [Shazda Asad](#i03616) · [Thalith Mamluk](#i03617) · [Urkath Greyface](#i03618) · [Wislen Mamluk](#i03619)

## I03620

**a banished Kerran** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/a_banished_Kerran.lua)

NPC candidates 74040

**Inputs** · hail / puab sent me / remains of Thipt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/a_banished_Kerran.lua#L7) Rrrrrr, Away, punishment, frrrom, death, prrrr, isle · standing, conflict |
| event\_say · 8 | e.message:findi("puab sent me") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/a_banished_Kerran.lua#L9) Prrr, Master, Puab, Show, prrroof · question |
| event\_say · 10 | e.message:findi("remains of Thipt") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/a_banished_Kerran.lua#L11) Clawknight, Thipt, Ashen, Prrr, Together, Separated, Prr, Humerus, Handled, Mace, Ribcage, Chest, Armor, Cat · directions, conflict |
| event\_trade · 17 | Puab's Token #12369 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/a_banished_Kerran.lua#L18) \[remains of Thipt\] · Ashen, Order, Prrr, Combine, Thipt, redemption, expecting, remains, native, rejoin · request • SummonItem Box With Pawprints #17985 |
| event\_trade · 20 | Box of Cat Bones #12371 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/a_banished_Kerran.lua#L21) Prrr, Ashen, Puab, Farrrwell, parchment, serrrved, tattered, brother, message · request, gratitude • SummonItem Tattered Parchment #28055 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03606

**Allix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Allix.lua)

NPC candidates 74073

**Inputs** · hail / mighty warrior / one thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Allix.lua#L7) \[mighty warrior\] · Rrraaarrr, furless, warrior, mighty, study · greeting, question |
| event\_say · 8 | e.message:findi("mighty warrior") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Allix.lua#L9) \[one thing\] · Errr, Allix, Pasdar, training, missing, nervous, warrior, become |
| event\_say · 10 | e.message:findi("one thing") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Allix.lua#L11) Allix, Ajrah, Powerful, Pasdar, Leaf, Seek, Eastern, Plains, Karana, treasured, twisted, hold's, keep's, strong · request, directions |
| event\_trade · 17 | Ajrah Leaf #6349 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Allix.lua#L18) Ajrah, Raaarrr, Leaf, Allix, treasured, destined, mighty, unsure, saiar · request, gratitude • SummonItem Erudehide Tunic #1120 • AddEXP 25 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03607

**Errrak Thickshank** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Errrak_Thickshank.lua)

NPC candidates 74055

**Inputs** · hail / help / talisman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Errrak_Thickshank.lua#L7) \[cannot help\] · Graalf, furless, waste, lies, sick, talk · question |
| event\_say · 8 | e.message:findi("help") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Errrak_Thickshank.lua#L9) \[talismans\] · Graalf, talismans, sickness, shamans, ward |
| event\_say · 10 | e.message:findi("talisman") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Errrak_Thickshank.lua#L11) Errr, antidote, tiger's, tigerrr, village, aviaks · question |
| event\_trade · 17 | Giant Snake Fang #7005 + Aviak Charm #13737 + Tiger Skin #13762 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Errrak_Thickshank.lua#L18) Graalf, Errrak, wandering, talisman, believe, bought, shaman · request, gratitude • SummonItem Bone Talisman #10139 • Faction Kerra Isle #382 10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03608

**Falthrik Lothoro** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua)

NPC candidates 74030

**Inputs** · Hail / stories / listen / history / legends / golden time / united / destroyed / old customs and traditions / males / place

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L6) \[stories / listen\] · Grrrreetings, Falthrik, Seat, traveler, yourself, stories, listen, tells |
| event\_say · 7 | e.message:findi("stories") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L8) Falthrik, Years, Falthrik's, knowledge, powerful, teaching, weakened, amusing |
| event\_say · 9 | e.message:findi("listen") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L10) \[history\] · Rrrrr, Falthrik, Most, Kerrans, translate, history, present, stories, common |
| event\_say · 11 | e.message:findi("history") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L12) \[legends\] · Kejaan, Wherever, beginning, remembers, legends, lineage, stories · question |
| event\_say · 13 | e.message:findi("legends") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L14) \[golden time\] · Kejaan, Odus, Kerrans, Together, companions, splintered, journeyed, knowledge, fighting |
| event\_say · 15 | e.message:findi("golden time") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L16) \[united\] · Rrrrr, Kejaan, Kerran, Made, civilization, companions, splintered, strength, golden |
| event\_say · 17 | e.message:findi("united") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L18) \[destroyed\] · Kerrans, Elves, Kerra, Erudites, achievements, eventually, destroyed, hundreds, dwarves |
| event\_say · 19 | e.message:findi("destroyed") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L20) \[old customs and traditions\] · Destroyed, Tried, Kerran, Cities, Kerrans, Erudites, Poets, traditions, continued, children, warriors, writings · directions, standing |
| event\_say · 21 | e.message:findi("old customs and traditions") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L22) \[males\] · Kerran, Kerrans, protectors, worshipped, greatest, organize, stronger |
| event\_say · 23 | e.message:findi("males") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L24) \[place\] · Male, Kerran, Females, Kerrans, understand, quicker, smaller, female, guards |
| event\_say · 25 | e.message:findi("place") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Falthrik_Lothoro.lua#L26) Young, Old, Males, Kerra, Females, Rrrrr, tradespeople, teaching, leaders, shamans, spirits |

## I03609

**Feren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feren.lua)

NPC candidates 74028

**Inputs** · hail / fish / razortooth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feren.lua#L7) \[fish\] · Rarr, Feren, catches, fisher, means, fish |
| event\_say · 8 | e.message:findi("fish") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feren.lua#L9) \[Razortooth\] · Tasty, Feren, Kerran, Rrrrr, Razortooth, catches, always, bother, fishes, though |
| event\_say · 10 | e.message:findi("razortooth") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feren.lua#L11) Rrrrrr, Razortooth, Feren's, Feren, Maybe, possessions, dangerous, grateful, forever, months · request |
| event\_trade · 17 | Razor Tooth #6348 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feren.lua#L18) Razortooth, Truly, Feren, forever, fisher, catch, owing · request • SummonItem Kerran Fishingpole #1062 • Faction Kerra Isle #382 10 • AddEXP 18000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03610

**Feskr Drinkmaker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feskr_Drinkmaker.lua)

NPC candidates 74058

**Inputs** · hail / problem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feskr_Drinkmaker.lua#L7) \[problem\] · Erh, Feskr, problem, leave · standing, question |
| event\_say · 8 | e.message:findi("problem") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feskr_Drinkmaker.lua#L9) Orrderrr, Feskr, Tunare's, Finest, Rrrr, thunderhoof, backpack, handmade, mushroom, rrequest · request, trade, question |
| event\_trade · 15 | Tunare's Finest #12360 + Thunderhoof Mushroom #14914 + Tea Leaves #14915 + Hand Made Backpack #17969 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Feskr_Drinkmaker.lua#L16) Ahhh, Kerrans, Maybe · request • SummonItem Rough Leather Sack #17032 • Faction Kerra Isle #382 5 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03611

**Iffrir Soulcaller** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Iffrir_Soulcaller.lua)

NPC candidates 74023

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Iffrir_Soulcaller.lua#L6) Hrrrm, Iffrir, permitted, priestess, selling, village, drinks |

## I03621

**kerran tseq** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/kerran_tseq.lua)

NPC candidates 74003, 74004

**Inputs** · hail / toy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/kerran_tseq.lua#L7) \[toy\] · Errr, funny, smell · request, question |
| event\_say · 8 | e.message:findi("toy") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/kerran_tseq.lua#L9) Gnome, person, short · request, conflict |
| event\_trade · 15 | Gnome Tinkered Toy #6344 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/kerran_tseq.lua#L16) Rreeee, Shiny, anymore, play • SummonItem Kerran Toy #13748 • Faction Kerra Isle #382 20 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03612

**Kirran Mirrah** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Kirran_Mirrah.lua)

NPC candidates 74119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Smelly Sealed Bag #9968 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Kirran_Mirrah.lua#L8) Ahhhhhhhh, Die, believe, heretic, can't, evil · conflict • attack player.Name • SummonItem Karran's Head #9967 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03613

**Marl Kastane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua)

NPC candidates 74089

**Inputs** · hail / will of Innoruuk / prophecy / Lhranc / one / curse / prediction / secret plan / I will complete the ritual

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L9) Begone, require, things · standing |
| event\_say · 10 | e.message:findi("will of Innoruuk") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L11) generations, creation, prophecy, revealed, friend |
| event\_say · 12 | e.message:findi("prophecy") and faction \>= 42 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L15) Gerot, Paineel, family's, brother, depends, destiny, whether · request, directions • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L16) Ages, Glohnor, Lightbringer, Lhranc, Prince, Hate, destruction, brothers, favored, pompous, suppose · request • SummonItem Seal of Kastane #14375 |
| event\_say · 18 | e.message:findi("Lhranc") and faction \>= 44 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L19) Lhranc, depression, wandered, deserts, sinking, deeper |
| event\_say · 20 | e.message:findi("one") and faction \>= 44 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L21) Innoruuk, Lhranc, forsaken, powerful, weapon, enemy, given · hunt |
| event\_say · 22 | e.message:findi("curse") and faction \>= 44 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L23) Glohnor, Lightbringer, Lhranc, contemptible, transformed, discovered, deformed, spectral |
| event\_say · 24 | e.message:findi("prediction") and faction \>= 44 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L25) Kyrenna, Lhranc, Glohnor, resurrect, clutches, prophecy, escape, states |
| event\_say · 26 | e.message:findi("secret plan") and faction \>= 44 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L27) Kyrenna, discovered, escapes, remains, indeed, resort |
| event\_say · 28 | e.message:findi("I will complete the ritual") and faction \>= 44 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L29) innocent, choice, shroud, blood, stain · conflict |
| event\_trade · 36 | faction \>= 43 and Note to Marl #14376 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L37) widening, panic, reads, eyes, note • Faction Truespirit #404 1 |
| event\_trade · 39 | faction \>= 51 and Blood of Kyrenna #14381 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L40) Glohnor, shroud, spirit, place, item · request, directions • Faction Truespirit #404 7 • SummonItem Dark Shroud #14377 |
| event\_trade · 43 | faction \>= 58 and Glohnor wrappings #14379 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Marl_Kastane.lua#L44) You've, gratitude, eternal, accept, done • Faction Truespirit #404 7 • SummonItem Will of Innoruuk #14370 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03614

**Melixis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua)

NPC candidates 74076

**Inputs** · hail / shiny tings / dull ring / kinda shiny ring / really shiny ring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua#L7) \[shiny tings\] · hairrrrless, gathered, ourrrrr, welcome, browse · greeting |
| event\_say · 8 | e.message:findi("shiny tings") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua#L9) \[dull ring / kinda shiny ring / really shiny ring\] · jourrrrneies, interested, collected, prrrrice, parrrrt |
| event\_say · 10 | e.message:findi("dull ring") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua#L11) Rrrrrow, bracket, looking, mildew, dull, ring · request |
| event\_say · 12 | e.message:findi("kinda shiny ring") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua#L13) brrrring, faerix, spores, kinda, shiny · request |
| event\_say · 14 | e.message:findi("really shiny ring") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua#L15) degenerated, favorite, part, weed |
| event\_trade · 21 | Guk Bracket Mildew #14042 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua#L22) dull, item, ring · gratitude • SummonItem Copper Ring #13733 |
| event\_trade · 24 | Faerix Spores #14043 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua#L25) agreed, gotten, spores, asked, ring • SummonItem Silver Ring #13731 |
| event\_trade · 27 | Degenerated Guk Weed #14044 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Melixis.lua#L28) Excellent, brought, gladly, ring, weed · request • SummonItem Gold Ring #13732 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03615

**Roary Fishpouncer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Roary_Fishpouncer.lua)

NPC candidates 74069

**Inputs** · hail / rrrare fish

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Roary_Fishpouncer.lua#L7) \[rrrare fish\] · Rrrr, Perrrhaps, demonstrate, prrreparing, specialty, catching, rrrare · request, question |
| event\_say · 8 | e.message:findi("rrrare fish") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Roary_Fishpouncer.lua#L9) Rrrr, Unforrrtunately, Nektulos, prrreparrred, delectable, surrrvives, darkwater, fisherman |
| event\_trade · 15 | Raw Darkwater Piranha #12318 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Roary_Fishpouncer.lua#L16) Rrrr, Ourrr, fisherrrman, alrrrready, prrrepared, waterrring, rrreapply • SummonItem Kerran Fishing Spear #7027 • Faction Kerra Isle #382 10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03616

**Shazda Asad** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Shazda_Asad.lua)

NPC candidates 74032

**Inputs** · hail / sejah

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Shazda_Asad.lua#L7) \[Sejah\] · Rrrr, Asad, Shazda, Kerran, Sejah, Erudites, fighting, heritage, soldiers, ensure, safety |
| event\_say · 8 | e.message:findi("sejah") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Shazda_Asad.lua#L9) Toxxulia, Forest, Erudite, constantly, emissaries, matriarchs, territory, devotion · request |
| event\_trade · 15 | Emissary Head #12319 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Shazda_Asad.lua#L16) Excellent, Sentinel, Creot, willingness, murderous, sentries, dispose, enemies · request • Faction Kerra Isle #382 20 • GiveCash 0, 6, 0, 0 • SummonItem Kejaar Totem #10343 • AddEXP 5000 |
| event\_trade · 21 | Sentinel Creot's Head #12438 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Shazda_Asad.lua#L22) bracer, member, proven, status, brave • SummonItem Sejah Ghulam Bracer #3147 • Faction Kerra Isle #382 30 • AddEXP 6500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03617

**Thalith Mamluk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Thalith_Mamluk.lua)

NPC candidates 74074

**Inputs** · hail / rats

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Thalith_Mamluk.lua#L7) \[rrrats\] · Wha, Rarrrr, Thalith, concentrate, botherring, rrrats, water, fish · standing, question |
| event\_say · 8 | e.message:findi("rats") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Thalith_Mamluk.lua#L9) Rats, Small, Errr, Maybe, Sharptooth, position, baddest, beasts, little, brown · request, hunt, standing, question |
| event\_trade · 15 | Sharp Tooth #6347 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Thalith_Mamluk.lua#L16) Errr, Thalith, thanks, charm, years, i've, it's · request, hunt, gratitude, question • SummonItem Fishbone Necklace #1061 • Faction Kerra Isle #382 2 • AddEXP 18000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03618

**Urkath Greyface** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Urkath_Greyface.lua)

NPC candidates 74022

**Inputs** · hail / favor / sylvani leaf

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Urkath_Greyface.lua#L11) \[favor\] · Errr, Urrrkath, furrrless, person, favor, type · greeting, question |
| event\_say · 12 | e.message:findi("favor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Urkath_Greyface.lua#L13) \[Sylvani Leaf\] · Grrreatful, Sylvani, Leaf, rrrrreward, brrrring, special, verrrry, called |
| event\_say · 14 | e.message:findi("sylvani leaf") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Urkath_Greyface.lua#L15) frrrrrom, ourrrrrr, farrrrr, exists, forest |
| event\_trade · 21 | Sylvani Leaf #1155 |  |
| event\_trade · 21>22 | Sylvani Leaf #1155 → not faction\_ok(e) | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Urkath_Greyface.lua#L23) Errr, Urrrkath, favors • SummonItem Sylvani Leaf #1155 |
| event\_trade · 21>25 | Sylvani Leaf #1155 → otherwise | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Urkath_Greyface.lua#L26) Excellent, Herrre, rrrreward, promised, believe, can't, found • SummonItem Worn Leather Shoulderpads #2045 • Faction Kerra Isle #382 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03619

**Wislen Mamluk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Wislen_Mamluk.lua)

NPC candidates 74005

**Inputs** · Hail / fish \| catfish / kerran / catfish

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Wislen_Mamluk.lua#L8) \[fish\] · Wislen, Leave, fishies, bother, trying, alone, fish · standing, question |
| event\_say · 9 | e.message:findi("fish") and not e.message:findi("catfish") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Wislen_Mamluk.lua#L10) \[Kerran\] · Fish, Wislen, Mamluk, Kerran, provide, warrior, fisher, happy, helps |
| event\_say · 11 | e.message:findi("kerran") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Wislen_Mamluk.lua#L12) \[catfish\] · Mostly, Wislen, catfish, today, luck |
| event\_say · 13 | e.message:findi("catfish") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Wislen_Mamluk.lua#L14) Kerra, Catfish, Wislen |
| event\_trade · 21 | Fresh Fish #13019 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Wislen_Mamluk.lua#L22) Fish • SummonItem Fresh Fish #13019 |
| event\_trade · 24 | Kerra Catfish #22748 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kerraridge/Wislen_Mamluk.lua#L25) Errr, Wislen, catfish, fishing, caught, thanks, poles · request, gratitude, question • SummonItem Kerran Fishing Pole #46996 • Faction Kerra Isle #382 5 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

