# soldungc · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i06649) · [a fiendish guardian](#i06650) · [a fireback spiderling](#i06651) · [a furious magma guardian](#i06652) · [an inflamed champion](#i06653) · [Culthor the Gatekeeper](#i06636) · [elemental reset](#i06642) · [fireback counter](#i06643) · [Fireback Queen](#i06637) · [fireback trigger](#i06644) · [Ghaib Zilal](#i06638) · [Gwaddry Aethadoc](#i06639) · [Hunter Gitog](#i06640) · [Kiliki](#i06641) · [lava champion](#i06645) · [lava construct](#i06646) · [lava vindicator](#i06647) · [player](#i06654) · [Protector of Fire](#i06648) · [the Firewatcher](#i06655)

## I06649

**** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/_.lua)

Empty file. No dialogue inferred.

## I06650

**a fiendish guardian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/a_fiendish_guardian.lua)

Empty file. No dialogue inferred.

## I06651

**a fireback spiderling** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/a_fireback_spiderling.lua)

Empty file. No dialogue inferred.

## I06652

**a furious magma guardian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/a_furious_magma_guardian.lua)

Empty file. No dialogue inferred.

## I06653

**an inflamed champion** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/an_inflamed_champion.lua)

Empty file. No dialogue inferred.

## I06636

**Culthor the Gatekeeper** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Culthor_the_Gatekeeper.lua)

Empty file. No dialogue inferred.

## I06642

**elemental reset** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523elemental_reset.lua)

Empty file. No dialogue inferred.

## I06643

**fireback counter** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523fireback_counter.lua)

Empty file. No dialogue inferred.

## I06637

**Fireback Queen** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Fireback_Queen.lua)

Empty file. No dialogue inferred.

## I06644

**fireback trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523fireback_trigger.lua)

Empty file. No dialogue inferred.

## I06638

**Ghaib Zilal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua)

NPC candidates 278106

**Inputs** · Hail / aid / lend me your strength / raw materials / weapon \| HelpGhaib \| 1 / treasure \| HelpGhaib \| 1 / blade \| HelpGhaib \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L8) \[aid\] · Quiet, Though, pathetic, presence, strength, kobolds, someone · conflict · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L8) See source |
| event\_say · 9 | e.message:findi("aid") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L10) \[lend me your strength\] · Solusek, destruction, infiltrated, excursions, stronghold, retrieve · directions · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L10) strength, lend |
| event\_say · 11 | e.message:findi("lend me your strength") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L12) \[raw materials\] · Excellent, Deeper, harnessing, creatures, elemental, materials, denizens · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L12) materials |
| event\_say · 13 | e.message:findi("raw materials") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L14) creatures, destroyed, different, materials, creature · request, directions, conflict |
| event\_say · 15 | qglobals\["HelpGhaib"\] == "1" and e.message:findi("weapon") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L16) \[treasure\] · You'll, During, frantically, excursion, overheard, territory, treasure · directions · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L16) treasure |
| event\_say · 17 | qglobals\["HelpGhaib"\] == "1" and e.message:findi("treasure") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L18) \[blade\] · Normally, Lord, Nagafen's, Nagafen, described, elemental, exquisite, shattered, clearing · conflict · variable • [L18 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L18) blade |
| event\_say · 19 | qglobals\["HelpGhaib"\] == "1" and e.message:findi("blade") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L20) True, different, fiercely, baubles, kobolds, recover · request • SummonItem ? #55260 |
| event\_trade · 27 | ? #55253 + ? #55254 + ? #55255 + ? #55256 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L28) \[weapon\] · infuse, nicely, temper, weapon · variable • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L28) weapon • set\_global "HelpGhaib", "1", 0, "F" |
| event\_trade · 30 | ? #55257 + ? #55258 + ? #55259 + ? #55260 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L31) Solusek, anticipated, beginning, complete, powerful, returned • [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Ghaib_Zilal.lua#L32) fiercely, infusing, radiant, broken, ground • QuestReward ? #55261 · XP 100000 · coin 0c 0s 0g 0p • delete\_global "HelpGhaib" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06639

**Gwaddry Aethadoc** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Gwaddry_Aethadoc.lua)

Empty file. No dialogue inferred.

## I06640

**Hunter Gitog** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Hunter_Gitog.lua)

Empty file. No dialogue inferred.

## I06641

**Kiliki** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523Kiliki.lua)

Empty file. No dialogue inferred.

## I06645

**lava champion** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523lava_champion.lua)

Empty file. No dialogue inferred.

## I06646

**lava construct** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523lava_construct.lua)

Empty file. No dialogue inferred.

## I06647

**lava vindicator** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/%2523lava_vindicator.lua)

Empty file. No dialogue inferred.

## I06654

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4 | NPC:Class() == "Rogue" and e.item.ID == 52346 → qglobals\["Fatestealer\_culth"\] == "1" and qglobals\["rogue\_solc\_chest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "rogue\_solc\_chest", "1", 5, "F" |
| event\_loot · 8>10 | NPC:Class() == "Wizard" and e.item.ID == 11619 → qglobals\["wiz\_solc\_chest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "wiz\_solc\_chest", "1", 5, "F" |
| event\_enter\_zone · 20 | qglobals.wiz\_epic == "2" | signal \_ · 278125, 100 |

## I06648

**Protector of Fire** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/Protector_of_Fire.lua)

Empty file. No dialogue inferred.

## I06655

**the Firewatcher** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/the_Firewatcher.lua)

NPC candidates 278001

**Inputs** · hail / open the portal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/the_Firewatcher.lua#L4) \[open the portal\] · Wouldn't, Gatekeeper, portal, reopen, sealed, call, gate · question · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/the_Firewatcher.lua#L4) portal, open |
| event\_say · 5 | e.message:findi("open the portal") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/the_Firewatcher.lua#L6) Gatekeeper, Doomfire, Hurry, fragments, beckon, cracks, portal, place · request, directions · variable |
| event\_trade · 14>15 | qglobals\["Fatestealer\_culth"\] == "1" and not el:IsMobSpawnedByNpcTypeID(278005) → Crystallized Shard of Doomfire #21339 + Foul Doomfire Brimstone #21342 + Igneous Rock of Doomfire #21340 + Pile of Doomfire Ash #21341 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungc/the_Firewatcher.lua#L17) Gatekeeper, opening, comes, trick, gate, it's • spawn2 #Culthor\_the\_Gatekeeper · 278005, 0, 0, -543, 705, 25, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

