# The Fungus Grove · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Caller Groo](#i02314) · [Caller Murkin](#i02315) · [Caller Torgal](#i02316) · [Lupot Nukla](#i02317) · [Rebecca Cabbageleaf](#i02318) · [Rictor Asmot](#i02319) · [Scout Halmia](#i02320) · [Thar Anton](#i02321)

## I02314

**Caller Groo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/%2523Caller_Groo.lua)

Empty file. No dialogue inferred.

## I02315

**Caller Murkin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/%2523Caller_Murkin.lua)

Empty file. No dialogue inferred.

## I02316

**Caller Torgal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/%2523Caller_Torgal.lua)

Empty file. No dialogue inferred.

## I02317

**Lupot Nukla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua)

NPC candidates 157117

**Inputs** · elder spirit sent me \| shaman\_epic \| 1 / idea \| shaman\_epic \| 1 / hail \| shaman\_epic \| 1 / hail \| shaman\_epic \| 8 / taken by force \| shaman\_epic \| 8 / protected \| shaman\_epic \| 10 / trusik \| shaman\_epic \| 10 / prevailed \| shaman\_epic \| 10 / see \| shaman\_epic \| 10 / great gift \| shaman\_epic \| 10 / talisman \| shaman\_epic \| 10

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("elder spirit sent me") and qglobals\["shaman\_epic"\] == "1" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L7) Shhh, You'll, Darnit, fungus, scare, fool, idea, rare · standing, conflict, question |
| event\_say · 8 | e.message:findi("idea") and qglobals\["shaman\_epic"\] == "1" | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L9) Odd, disappears, elephants, giveaway, reactive, ability · request, directions |
| event\_say · 10 | e.message:findi("hail") and qglobals\["shaman\_epic"\] == "1" and player:HasItem(57620) | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L11) Surprising, Didn't, knowledge, figure, muster, potion, spirit |
| event\_say · 12 | e.message:findi("hail") and qglobals\["shaman\_epic"\] == "8" | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L13) \[taken by force\] · Word, difficult, continue, received, journey, proceed · request, directions, greeting · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L13) force, taken |
| event\_say · 14 | e.message:findi("taken by force") and qglobals\["shaman\_epic"\] == "8" | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L15) Over, Taelosia, Muramites, Undari, Perunea, Norrath's, perseverance, themselves, necklace, overcome, peaceful · request, directions • set\_global "shaman\_epic", "9", 5, "F" |
| event\_say · 17 | e.message:findi("protected") and qglobals\["shaman\_epic"\] == "10" | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L18) \[trusik\] · Undari, Taelosian, Taelosians, Nihilia, Trushar, worshipped, convinced, religious, fanatics, peaceful · variable • [L18 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L18) trusik |
| event\_say · 19 | e.message:findi("trusik") and qglobals\["shaman\_epic"\] == "10" | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L20) \[prevailed\] · Taelosians, Undari, consciousness, eventually, mountains, prevailed, believed · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L20) prevailed |
| event\_say · 21 | e.message:findi("prevailed") and qglobals\["shaman\_epic"\] == "10" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L22) \[see\] · Undari's, Spirit, Perseverance, particularly, unwavering, attention, awareness, spiritual · request · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L22) See source |
| event\_say · 23 | e.message:findi("see") and qglobals\["shaman\_epic"\] == "10" | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L24) \[great gift\] · Undari, Trushar, Natimbi, beautiful, sentenced, steadfast, necklace, polished · gratitude · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L24) gift |
| event\_say · 25 | e.message:findi("great gift") and qglobals\["shaman\_epic"\] == "10" | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L26) \[talisman\] · Undari, henceforth, appeared, humility, necklace, overcome · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L26) talisman |
| event\_say · 27 | e.message:findi("talisman") and qglobals\["shaman\_epic"\] == "10" | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L28) Ruchu, particular, acquired, complete, counting, ethereal · hunt, directions |
| event\_trade · 35 | qglobals\["shaman\_epic"\] == "9" and ? #57401 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L36) \[protected\] · Muramites, Undari, protected, necklace, powerful, remained, traveled · question · variable • [L36 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L36) protected • set\_global "shaman\_epic", "10", 5, "F" |
| event\_trade · 39 | qglobals\["shaman\_epic"\] == "10" and ? #57403 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Lupot_Nukla.lua#L40) Ruchu, Spirit, Enlightenment, protected, necklace, prepared, drawing, satchel · request · variable • SummonItem ? #57551 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02318

**Rebecca Cabbageleaf** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Rebecca_Cabbageleaf.lua)

Empty file. No dialogue inferred.

## I02319

**Rictor Asmot** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Rictor_Asmot.lua)

Empty file. No dialogue inferred.

## I02320

**Scout Halmia** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Scout_Halmia.lua)

Empty file. No dialogue inferred.

## I02321

**Thar Anton** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fungusgrove/Thar_Anton.lua)

Empty file. No dialogue inferred.

