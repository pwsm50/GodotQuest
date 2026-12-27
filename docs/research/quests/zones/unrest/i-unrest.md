# The Estate of Unrest · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Candy Man](#i07553) · [Casper](#i07554) · [Crabby the Rotten](#i07555) · [Evil Brain Eater](#i07556) · [Eviler Brain Eater](#i07557) · [Evilerer Brain Eater](#i07558) · [Halloween Trigger](#i07559) · [Imp-ossible](#i07560) · [Jack o Lantern](#i07561) · [Khrix Fritchoff](#i07562) · [Khrixs Abomination](#i07563) · [Not So Evil Brain Eater](#i07564) · [Serra](#i07565) · [Super Ghoul of Unlimited Power](#i07566) · [Tiny Jack](#i07567) · [Werewolf of DOOOOOOOM](#i07568)

## I07553

**Candy Man** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Candy_Man.lua)

Empty file. No dialogue inferred.

## I07554

**Casper** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Casper.lua)

Empty file. No dialogue inferred.

## I07555

**Crabby the Rotten** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Crabby_the_Rotten.lua)

Empty file. No dialogue inferred.

## I07556

**Evil Brain Eater** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Evil_Brain_Eater.lua)

Empty file. No dialogue inferred.

## I07557

**Eviler Brain Eater** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Eviler_Brain_Eater.lua)

Empty file. No dialogue inferred.

## I07558

**Evilerer Brain Eater** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Evilerer_Brain_Eater.lua)

Empty file. No dialogue inferred.

## I07559

**Halloween Trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Halloween_Trigger.lua)

Empty file. No dialogue inferred.

## I07560

**Imp-ossible** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Imp-ossible.lua)

Empty file. No dialogue inferred.

## I07561

**Jack o Lantern** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Jack_o_Lantern.lua)

Empty file. No dialogue inferred.

## I07562

**Khrix Fritchoff** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Khrix_Fritchoff.lua)

NPC candidates 63082, 990460

**Inputs** · powder of reanimation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("powder of reanimation") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Khrix_Fritchoff.lua#L9) Greater, Lightstone, Fire, Beetle, Eye, abomination, reanimation, terrible, created, powder · question |
| event\_say · 10 | otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Khrix_Fritchoff.lua#L11) Close, hiding, door, fool, gone, spot · request, standing, conflict |
| event\_trade · 18 | Greater Lightstone #10400 or Fire Beetle Eye #10307 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Khrix_Fritchoff.lua#L19) uncontrollable, abomination, destroying, creation, powerful · standing • Faction Dark Reflection #238 1 • Faction Eldritch Collective #245 -1 • Faction Gem Choppers #255 -1 • Faction Deepmuses #240 -1 • AddEXP 1000 • unique\_spawn Khrix\_Abomination · 63111, 0, 0, 60, 622, 20, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07563

**Khrixs Abomination** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Khrixs_Abomination.lua)

Source text matches [T05428](../../zones/unrest/t-unrest.md#t05428). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I07564

**Not So Evil Brain Eater** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Not_So_Evil_Brain_Eater.lua)

Empty file. No dialogue inferred.

## I07565

**Serra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Serra.lua)

NPC candidates 63029

**Inputs** · hail / something / doll / note

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Serra.lua#L4) \[something\] · home, lost · greeting, question |
| event\_say · 5 | e.message:findi("something") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Serra.lua#L6) birthday, leave, doll, hurt · request, standing, question |
| event\_say · 7 | e.message:findi("doll") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Serra.lua#L8) remember, claps, goody, hands, gave |
| event\_say · 9 | e.message:findi("note") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Serra.lua#L10) leave, place, hope · directions, standing, question • SummonItem Ripped Qeynos Bards Guild Flyer #20374 |
| event\_trade · 18 | Mechanical Doll #20370 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Serra.lua#L19) Baenar, Serra, Bye, understand, begins, father, dolly, fade · request, gratitude, standing • SummonItem Note for Baenar #20371 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07566

**Super Ghoul of Unlimited Power** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Super_Ghoul_of_Unlimited_Power.lua)

Empty file. No dialogue inferred.

## I07567

**Tiny Jack** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Tiny_Jack.lua)

Empty file. No dialogue inferred.

## I07568

**Werewolf of DOOOOOOOM** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/unrest/Werewolf_of_DOOOOOOOM.lua)

Empty file. No dialogue inferred.

