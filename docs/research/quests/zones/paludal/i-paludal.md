# The Paludal Caverns · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[156057](#i04456) · [156062](#i04457) · [156063](#i04458) · [156098](#i04459) · [156099](#i04460) · [A rain of spores](#i04461) · [Arly Golyeck](#i04462) · [Daesorak Steelknuckle](#i04463) · [Diojb Waksom](#i04464) · [Farlol Duriclo](#i04465) · [Noppta Mottun](#i04466) · [Overslo Herlsal](#i04467)

## I04456

**156057** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/156057.lua)

Empty file. No dialogue inferred.

## I04457

**156062** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/156062.lua)

Empty file. No dialogue inferred.

## I04458

**156063** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/156063.lua)

Empty file. No dialogue inferred.

## I04459

**156098** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/156098.lua)

Empty file. No dialogue inferred.

## I04460

**156099** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/156099.lua)

Empty file. No dialogue inferred.

## I04461

**A rain of spores** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/A_rain_of_spores.lua)

NPC candidates 156117

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 65, ex + 65, ey - 65, ey + 65, ez - 10, ez + 20 |
| event\_enter · - | — | CastSpell 2770, player.ID, 0, 0 |
| event\_enter · - | — | depop\_with\_timer |

## I04462

**Arly Golyeck** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua)

NPC candidates 156110

**Inputs** · hail / small job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua#L6) \[small job\] · Don't, Seems, Stanos, First, Whichever, foremost, pressing, yourself, already, dilemma · request, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua#L6) small |
| event\_say · 7 | e.message:findi("small job") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua#L8) Right, Normally, indisposed, assistant, difficult, properly, secluded · request • SummonItem Collection Satchel #8775 • SummonItem ? #52332 |
| event\_trade · 18 | qglobals\["Fatestealer"\] == "1" and Satchel of Poisons #9810 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua#L19) accepts, cradles, poisons, satchel, gently • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua#L20) Which, There's, entrusting, understand, assistant, carefully, extremely · gratitude · variable • [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua#L21) Arly, revealing, coerced, secret • set\_global "Fatestealer\_pl", "1", 5, "F" |
| event\_trade · 23 | qglobals\["Fatestealer"\] == "1" and qglobals\["Fatestealer\_gem"\] == nil and ? #52353 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua#L24) There's, entrusting, understand, extremely, reapplied, combined · gratitude • [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Arly_Golyeck.lua#L25) Arly, revealing, coerced, secret • set\_global "Fatestealer\_pl", "1", 5, "F" • set\_global "Fatestealer\_gem", "1", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04463

**Daesorak Steelknuckle** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Daesorak_Steelknuckle.lua)

Empty file. No dialogue inferred.

## I04464

**Diojb Waksom** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Diojb_Waksom.lua)

Empty file. No dialogue inferred.

## I04465

**Farlol Duriclo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Farlol_Duriclo.lua)

Empty file. No dialogue inferred.

## I04466

**Noppta Mottun** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Noppta_Mottun.lua)

Empty file. No dialogue inferred.

## I04467

**Overslo Herlsal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paludal/Overslo_Herlsal.lua)

Empty file. No dialogue inferred.

