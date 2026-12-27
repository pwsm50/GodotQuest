# Southern Felwithe · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Elishia Leafrunner](#i01787) · [Farios Elianos](#i01788) · [Joren Nobleheart](#i01789) · [Kinool Goldsinger](#i01790) · [Niola Impholder](#i01791) · [player](#i01795) · [Tarker Blazetoss](#i01792) · [Thwinose Vilgarn](#i01793) · [Yuin Starchaser](#i01794)

## I01787

**Elishia Leafrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Elishia_Leafrunner.lua)

NPC candidates 62017

**Inputs** · letter back to him

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("letter back to him") | SummonItem Letter to Jeremy #8970 |
| event\_trade · 13 | Letter to Elishia #8969 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Elishia_Leafrunner.lua#L14) \[letter back to him\] · grandson, recently, haven't, letter, taking · gratitude, question • Faction Keepers of the Art #275 10 • Faction King Tearis Thex #279 10 • Faction Faydarks Champions #246 10 • Faction The Dead #239 -10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01788

**Farios Elianos** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Farios_Elianos.lua)

NPC candidates 62018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7>8 | player:GetFaction(NPC) \< 5 → Crushed Pot #20457 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Farios_Elianos.lua#L9) Apparently, Nora, She'll, deficient, groceries, mentally, shopping, cracked · request, question • SummonItem Grocery List #20458 |
| event\_trade · 7>11 | player:GetFaction(NPC) \< 5 → Bag of Provisions #20459 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Farios_Elianos.lua#L12) Here's, citizens, rendered, services, receipt, across · trade • SummonItem Receipt #20474 • GiveCash 3, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01789

**Joren Nobleheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Joren_Nobleheart.lua)

NPC candidates 62000

**Inputs** · hail / sent by the king / accept

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Joren_Nobleheart.lua#L6) King, matter, urgent, hand, hope, sent |
| event\_say · 7 | e.message:findi("sent by the king") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Joren_Nobleheart.lua#L8) Chardokian, Firiona, Vie, King, Tearis, Thex, Chardok, Mountain, disappearance, individuals, familiar, learned, ordered · question |
| event\_say · 9 | e.message:findi("accept") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Joren_Nobleheart.lua#L10) Gather, Chardok, Overking, Bathezid, involvement, kidnapping, forces, living, strike · request, trade |
| event\_trade · 17 | Head of a Prince #10627 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Joren_Nobleheart.lua#L18) Vengeance, However, King, Firiona, King's, Chalice, appreciation, fufilled, returned, efforts, honored • AddEXP 100000 • SummonItem Chalice of Kings #10608 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01790

**Kinool Goldsinger** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua)

NPC candidates 62020

**Inputs** · hail / favor / enchanted bow / rain caller / fairie folk / gold dust / remaining component

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18778) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L11) High, Elf, Kinool, Goldsinger, Guild, Master, Enchanters, Felwithe, enchanters', apprentice, important, inventory, platform · greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L17) \[favor\] · welcome, favor · greeting, question |
| event\_say · 18 | e.message:findi("favor") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L19) thought, anyway, myself, really, second · gratitude |
| event\_say · 20 | e.message:findi("enchanted bow") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L21) \[Rain Caller\] · Alas, Another, Rain, Caller, ranger, search |
| event\_say · 22 | e.message:findi("rain caller") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L23) \[deal with the fairie folk / remaining components\] · Rain, Caller, Trueshot, Unfortunately, Someone, components, available, enchanted, remaining, ranger's · request |
| event\_say · 24 | e.message:findi("fairie folk") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L25) \[fairie gold dust\] · Joleena, Keepers, Faydwer, princess, deliver, refuses, stopped, fairie · request, trade |
| event\_say · 26 | e.message:findi("gold dust") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L27) Fairie, enchanted, princess, create, powder, dust · trade |
| event\_say · 28 | e.message:findi("remaining component") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L29) \[fairie gold dust\] · Trueshot, 3000, Rain, Caller, components, enchanted, remaining, donation, longbow · trade |
| event\_trade · 36 | Enrollment Letter #18778 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L37) Kinool, Master, Enchanter, Keepers, Art, Yuin, Starchaser, developing, gathering, training, hunting, welcome · greeting • SummonItem Torn Training Robe\* #13593 • Faction Keepers of the Art #275 100 • Faction King Tearis Thex #279 25 • Faction Faydarks Champions #246 15 • Faction The Dead #239 -25 • AddEXP 100 |
| event\_trade · 45 | Pouch of Gold Dust #12333 + Wooden Heart #12334 + Trueshot Longbow #8401 + gold 3000 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Kinool_Goldsinger.lua#L46) Fine, Rain, Caller, reward, work · gratitude • AddEXP 5000 • SummonItem Rain Caller #8402 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01791

**Niola Impholder** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Niola_Impholder.lua)

NPC candidates 62021

**Inputs** · hail / fetch

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18777) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Niola_Impholder.lua#L11) High, Elf, Keepers, Art, beautiful, inventory, training, bedroom, begin · greeting, question |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Niola_Impholder.lua#L17) \[fetch\] · Keepers, Art, components, welcome, willing, fetch, spell · request, greeting, question · variable |
| event\_say · 18 | e.message:findi("fetch") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Niola_Impholder.lua#L19) researching, willing, reward, scroll, spell · request, gratitude |
| event\_trade · 26 | Bat Wing #13068 + Bat Wing #13068 + Bat Wing #13068 + Bat Wing #13068 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Niola_Impholder.lua#L27) exactly · gratitude • SummonItem pool Spell: Flare #15310 \| Spell: Shield of Fire #15332 • Faction Keepers of the Art #275 2 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • AddEXP 40 |
| event\_trade · 35 | Enrollment Letter #18777 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Niola_Impholder.lua#L36) Niola, Impholder, Master, Magician, Keepers, Art, Yuin, Starchaser, developing, gathering, training, hunting, welcome · greeting • SummonItem Faded Training Robe\* #13592 • Faction Keepers of the Art #275 100 • Faction King Tearis Thex #279 25 • Faction Faydarks Champions #246 15 • Faction The Dead #239 -25 • AddEXP 100 |
| event\_trade · 44 | Torn Drawing #18902 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Niola_Impholder.lua#L45) adventurer, supposed, valiant, assume, reward · gratitude, question • SummonItem Gossamer Robe #1307 • AddEXP 30000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01795

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/player.lua#L7) Thwinose, Vilgarn, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I01792

**Tarker Blazetoss** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Tarker_Blazetoss.lua)

NPC candidates 62019

**Inputs** · hail / perform a task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18779) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Tarker_Blazetoss.lua#L11) Tarker, Blazetoss, High, Elf, Master, Read, important, inventory, bearings, training, against · request, greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Tarker_Blazetoss.lua#L17) \[perform a task\] · perform, study, task · greeting, question · variable |
| event\_say · 18 | e.message:findi("perform a task") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Tarker_Blazetoss.lua#L19) Faydark, component, wandering, brethren, efforts, reward · request, gratitude |
| event\_trade · 26 | Enrollment Letter #18779 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Tarker_Blazetoss.lua#L27) Keepers, Art, Tarker, You've, Wear, training, wizards', started, welcome, friend · request, greeting • SummonItem Faded Blue Robe\* #13542 • Faction Keepers of the Art #275 100 • Faction King Tearis Thex #279 25 • Faction Faydarks Champions #246 15 • Faction The Dead #239 -25 • AddEXP 100 |
| event\_trade · 35 | Black Wolf Skin #13758 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Tarker_Blazetoss.lua#L36) exactly · gratitude • SummonItem pool Bandages #13009 \| Copper Band #10004 \| Rusty Dagger #7007 \| Spell: Numbing Cold #15374 \| Worn Great Staff #6012 • Faction Keepers of the Art #275 10 • Faction King Tearis Thex #279 10 • Faction Faydarks Champions #246 10 • Faction The Dead #239 -10 • AddEXP 350 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01793

**Thwinose Vilgarn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua)

NPC candidates 62037

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Thwinose_Vilgarn.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01794

**Yuin Starchaser** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua)

NPC candidates 62036

**Inputs** · hail / robe and clothing / boots / cap / gloves / pantaloons / robe / sleeves / wristband / task / crushbone citadel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L8) \[robe and clothing\] · Keepers, Art, Yuin, Starchaser, Enchantment, Wizardry, Magery, Although, Felwithe, Koada, Dal, experiences, substitute, koada'dal · greeting |
| event\_say · 9 | e.message:findi("robe and clothing") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L10) \[task / cap / wristband / gloves / boots / sleeves / pantaloons / robe\] · Curing, Kit, Art, Keepers, assistance, pantaloons, depending, materials, outfitted · request, question • SummonItem Curing Kit #17125 |
| event\_say · 12 | e.message:findi("boots") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L13) \[silk thread\] · Art, Keepers, Boots, Curing, Kit, Tattered, Boot, Pattern, components, drakeling, necessary, combine, require • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 15 | e.message:findi("cap") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L16) \[silk thread\] · Art, Keepers, Cap, Curing, Kit, Tattered, Pattern, components, necessary, combine, require, pollen • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 18 | e.message:findi("gloves") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L19) \[silk thread\] · Art, Keepers, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, drakeling, necessary, combine, require • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 21 | e.message:findi("pantaloons") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L22) \[silk thread\] · Art, Keepers, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, drakeling, necessary, combine, require • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 24 | e.message:findi("robe") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L25) \[silk thread\] · Art, Keepers, Robe, Curing, Kit, Tattered, Pattern, components, drakeling, necessary, pristine, combine • SummonItem Tattered Robe Pattern #11395 |
| event\_say · 27 | e.message:findi("sleeves") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L28) \[silk thread\] · Art, Keepers, Sleeves, Curing, Kit, Tattered, Pattern, components, drakeling, necessary, combine, require • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 30 | e.message:findi("wristband") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L31) \[silk thread\] · Art, Keepers, Wristband, Curing, Kit, Tattered, Pattern, components, necessary, combine, require, pollen • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 33 | e.message:findi("task") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L34) \[Crushbone Citadel\] · Keepers, Art, Felwithe, Felwithes, Koada, Vie, Clan, Crushbone, Faydarks, Citadel, responsibilities, understanding, discovered, protective · directions |
| event\_say · 35 | e.message:findi("crushbone citadel") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L36) Citadel, Greater, Faydark, Orc, Thaumaturgist, Thaumaturgists, Spell, Book, Keepers, Art, possession, contents, entrance, northern · request, directions |
| event\_trade · 43 | Orc Thaumaturgists Spell Book #20293 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L44) Art, Keeper, Rough, Keepers, Initiate, Staff, Pristine, Forest, Drakeling, Scales, Arborean, Amber, acquired, touches · request, gratitude • SummonItem Rough Art Keepers Initiate Staff #20296 • Faction Keepers of the Art #275 10 • Faction King Tearis Thex #279 10 • Faction Faydarks Champions #246 10 • Faction The Dead #239 -10 • AddEXP 250 |
| event\_trade · 53 | Rough Art Keepers Initiate Staff #20296 + Pristine Forest Drakeling Scales #20271 + Arborean Amber #20274 | [L54 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwitheb/Yuin_Starchaser.lua#L54) Art, Keeper, drakeling, arborean, attaches, fashions, pristine • SummonItem Art Keepers Initiate Staff #20332 • Faction Keepers of the Art #275 10 • Faction King Tearis Thex #279 10 • Faction Faydarks Champions #246 10 • Faction The Dead #239 -10 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

