# Plane of Valor · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Mindless Minion](#i05321) · [A Planar Projection](#i05322) · [A Soldier of Marr](#i05323) · [A Squad Leader](#i05324) · [A Wandering Spirit](#i05318) · [A Wandering Spirit](#i05325) · [Abalin Goret](#i05326) · [Aerin-Dar](#i05319) · [An Apprentice Cartographer](#i05327) · [Avatar of Ralthazor](#i05328) · [Baltron Werters](#i05329) · [Boluen Areden](#i05330) · [Captain Ryglot Cupperhide](#i05331) · [Disciple of Tranquility](#i05320) · [Franzik Wells](#i05332) · [Grenic Drere](#i05333) · [Johaan Landro](#i05334) · [Katizm Banum](#i05335) · [Master Sergeant Aaramis Daryln](#i05336) · [Paralin Notion](#i05337) · [player](#i05347) · [Rahlgon](#i05338) · [Rammoc Mills](#i05339) · [Randle Cummings](#i05340) · [Ranin Tredbul](#i05341) · [Rylan Tragen](#i05342) · [Sergeant Amon Tillan](#i05343) · [Sergeant Johson Popoah](#i05344) · [Sergeant Lusahn Matthers](#i05345) · [Xaven White](#i05346)

## I05321

**A Mindless Minion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/A_Mindless_Minion.lua)

NPC candidates 208170, 208169, 208174, 208171, 208172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | depop |

## I05322

**A Planar Projection** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/A_Planar_Projection.lua)

Empty file. No dialogue inferred.

## I05323

**A Soldier of Marr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/A_Soldier_of_Marr.lua)

Empty file. No dialogue inferred.

## I05324

**A Squad Leader** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/A_Squad_Leader.lua)

Empty file. No dialogue inferred.

## I05318

**A Wandering Spirit** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/%2523A_Wandering_Spirit.lua)

Empty file. No dialogue inferred.

## I05325

**A Wandering Spirit** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/A_Wandering_Spirit.lua)

Empty file. No dialogue inferred.

## I05326

**Abalin Goret** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Abalin_Goret.lua)

Empty file. No dialogue inferred.

## I05319

**Aerin-Dar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/%2523Aerin-Dar.lua)

NPC candidates 208074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 80 |
| event\_spawn · - | — | set\_timer "respawn", 2 \* 1000 |
| event\_combat · 9 | e.joined | stop\_timer "respawn" |
| event\_combat · 11 | otherwise | set\_timer "respawn", 90000 |
| event\_hp · 17 | e.hp\_event == 80 | signal A\_Mindless\_Minion · 208172, 1 • AddToHateList NPC.HateTop, 1 • spawn2 A\_Mindless\_Minion · 208170, 0, 0, 485, 2744, 39, 257 • AddToHateList NPC.HateTop, 1 • spawn2 A\_Mindless\_Minion · 208170, 0, 0, 234, 2744, 39, 257 • set\_next\_hp\_event 60 • set\_next\_inc\_hp\_event 98 |
| event\_hp · 23 | e.hp\_event == 60 | signal A\_Mindless\_Minion · 208169, 1 • AddToHateList NPC.HateTop, 1 • spawn2 A\_Mindless\_Minion · 208170, 0, 0, 212, 2668, 39, 257 • AddToHateList NPC.HateTop, 1 • spawn2 A\_Mindless\_Minion · 208170, 0, 0, 511, 2668, 39, 257 • set\_next\_hp\_event 40 |
| event\_hp · 28 | e.hp\_event == 40 | signal A\_Mindless\_Minion · 208174, 1 • AddToHateList NPC.HateTop, 1 • spawn2 A\_Mindless\_Minion · 208170, 0, 0, 481, 2581, 39, 257 • AddToHateList NPC.HateTop, 1 • spawn2 A\_Mindless\_Minion · 208170, 0, 0, 239, 2581, 39, 257 • set\_next\_hp\_event 20 |
| event\_hp · 33 | e.hp\_event == 20 | signal A\_Mindless\_Minion · 208171, 1 • signal Rahlgon · 208022, 1 • AddToHateList NPC.HateTop, 1 • spawn2 A\_Mindless\_Minion · 208170, 0, 0, 291, 2518, 39, 257 • AddToHateList NPC.HateTop, 1 • spawn2 A\_Mindless\_Minion · 208170, 0, 0, 427, 2518, 39, 257 • AddToHateList NPC.HateTop, 1 • spawn2 Rahlgon · 208176, 0, 0, 359, 2500, 39, 257 |
| event\_hp · 41 | e.inc\_hp\_event == 98 | set\_next\_hp\_event 80 |
| event\_timer · 49 | e.timer == "respawn" | stop\_timer "respawn" • depop\_all 208170 • depop\_all 208176 • depop\_all 208172 • depop\_all 208169 • depop\_all 208174 • depop\_all 208171 • depop\_all 208022 • spawn2 A\_Mindless\_Minion · 208172, 0, 0, 485, 2744, 39, 257 • spawn2 A\_Mindless\_Minion · 208172, 0, 0, 234, 2744, 39, 257 • spawn2 A\_Mindless\_Minion · 208169, 0, 0, 212, 2668, 39, 257 • spawn2 A\_Mindless\_Minion · 208169, 0, 0, 511, 2668, 39, 257 • spawn2 A\_Mindless\_Minion · 208174, 0, 0, 481, 2581, 39, 257 • spawn2 A\_Mindless\_Minion · 208174, 0, 0, 239, 2581, 39, 257 • spawn2 A\_Mindless\_Minion · 208171, 0, 0, 291, 2518, 39, 257 • spawn2 A\_Mindless\_Minion · 208171, 0, 0, 427, 2518, 39, 257 • spawn2 Rahlgon · 208022, 0, 0, 359, 2500, 39, 257 |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · 202368, 0, 0, 359, 2500, 39, 257 |

## I05327

**An Apprentice Cartographer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/An_Apprentice_Cartographer.lua)

Empty file. No dialogue inferred.

## I05328

**Avatar of Ralthazor** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Avatar_of_Ralthazor.lua)

NPC candidates 220017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Avatar_of_Ralthazor.lua#L2) Couragebringer, fractured, blessing, whispers, sword · request |
| event\_spawn · - | — | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Avatar_of_Ralthazor.lua#L3) Champion, Valor, return, weapon, wield · request |
| event\_spawn · - | — | set\_timer "depop", 10000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I05329

**Baltron Werters** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua)

NPC candidates 208053

**Inputs** · hail / tired / Soldiers of Marr / other followers / exceptional swords / led / casualties / Couragebringer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10>11 | player:Class() == "Paladin" → e.message:findi("hail") | [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L12) tired |
| event\_say · 10>13 | player:Class() == "Paladin" → e.message:findi("tired") | [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L14) Soldiers, Marr • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L14) followers |
| event\_say · 10>17 | player:Class() == "Paladin" → e.message:findi("other followers") | [L18 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L18) exceptional, swords |
| event\_say · 10>19 | player:Class() == "Paladin" → e.message:findi("exceptional swords") | [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L20) See source |
| event\_say · 10>21 | player:Class() == "Paladin" → e.message:findi("led") | [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L22) casualties |
| event\_say · 10>23 | player:Class() == "Paladin" → e.message:findi("casualties") | [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L24) Couragebringer |
| event\_say · 10>25 | player:Class() == "Paladin" → e.message:findi("Couragebringer") | [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L26) Couragebringer, rebuild, willing • SummonItem ? #69901 |
| event\_say · 10>25>28 | player:Class() == "Paladin" → e.message:findi("Couragebringer") → qglobals\["pre\_pal"\] == nil | set\_global "pre\_pal", "1", 5, "F" |
| event\_timer · 36 | e.timer == "spawn" | stop\_timer "spawn" • spawn2 Avatar\_of\_Ralthazor · 220017, 0, 0, 189.58, 624.05, 193.88, 388.2 |
| event\_trade · 46 | qglobals\["pre\_pal"\] == "4" and ? #69912 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L47) Helmetthane, Sir, Rathalzor, fractured, returned, indeed, blade, guide • [L48 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Baltron_Werters.lua#L48) beautiful, language, foreign, begins, chant • set\_timer "spawn", 2000 • set\_global "pre\_pal", "5", 5, "F" • SummonItem ? #69913 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05330

**Boluen Areden** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Boluen_Areden.lua)

Empty file. No dialogue inferred.

## I05331

**Captain Ryglot Cupperhide** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Captain_Ryglot_Cupperhide.lua)

Empty file. No dialogue inferred.

## I05320

**Disciple of Tranquility** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/%2523Disciple_of_Tranquility.lua)

NPC candidates 208081

**Inputs** · hail / battle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | qglobals\["mnk\_epic20"\] == "3" → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/%2523Disciple_of_Tranquility.lua#L6) \[battle\] · Sign, Order, already, battle, obtain, bear, seal · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/%2523Disciple_of_Tranquility.lua#L6) battle |
| event\_say · 4>7 | qglobals\["mnk\_epic20"\] == "3" → e.message:findi("battle") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/%2523Disciple_of_Tranquility.lua#L8) Prepare, yourself, battle, lose · variable • attack player.Name |

## I05332

**Franzik Wells** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Franzik_Wells.lua)

Empty file. No dialogue inferred.

## I05333

**Grenic Drere** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Grenic_Drere.lua)

Empty file. No dialogue inferred.

## I05334

**Johaan Landro** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Johaan_Landro.lua)

Empty file. No dialogue inferred.

## I05335

**Katizm Banum** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Katizm_Banum.lua)

Empty file. No dialogue inferred.

## I05336

**Master Sergeant Aaramis Daryln** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Master_Sergeant_Aaramis_Daryln.lua)

Empty file. No dialogue inferred.

## I05337

**Paralin Notion** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Paralin_Notion.lua)

Empty file. No dialogue inferred.

## I05347

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/player.lua)

Empty file. No dialogue inferred.

## I05338

**Rahlgon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Rahlgon.lua)

NPC candidates 208176, 208022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | depop |

## I05339

**Rammoc Mills** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Rammoc_Mills.lua)

Empty file. No dialogue inferred.

## I05340

**Randle Cummings** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Randle_Cummings.lua)

Empty file. No dialogue inferred.

## I05341

**Ranin Tredbul** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Ranin_Tredbul.lua)

Empty file. No dialogue inferred.

## I05342

**Rylan Tragen** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Rylan_Tragen.lua)

Empty file. No dialogue inferred.

## I05343

**Sergeant Amon Tillan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Sergeant_Amon_Tillan.lua)

Empty file. No dialogue inferred.

## I05344

**Sergeant Johson Popoah** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Sergeant_Johson_Popoah.lua)

NPC candidates 208015

**Inputs** · hail / compound

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Sergeant_Johson_Popoah.lua#L3) \[compound\] · State, business, compound, leave · standing |
| event\_say · 4 | e.message:findi("compound") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Sergeant_Johson_Popoah.lua#L5) Che, Virtuson, Captain, Ryglot, leadership, guidance, command, primary, center · standing |

## I05345

**Sergeant Lusahn Matthers** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Sergeant_Lusahn_Matthers.lua)

Empty file. No dialogue inferred.

## I05346

**Xaven White** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/povalor/Xaven_White.lua)

Empty file. No dialogue inferred.

