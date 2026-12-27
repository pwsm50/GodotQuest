# Scarlet Desert · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a grol baku seer](#i06024) · [a sun reaver](#i06025) · [a sun revenant](#i06026) · [Disciple of Sun](#i06020) · [Elite Sun Revenant](#i06021) · [Jimmic Adle](#i06022) · [player](#i06027) · [The Gem Guardian](#i06023)

## I06024

**a grol baku seer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/a_grol_baku_seer.lua)

NPC candidates 175075

**Inputs** · hail / shamu eku

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/a_grol_baku_seer.lua#L3) \[shamu eku\] · Gobu, bakula, erila, shamu · question |
| event\_say · 4 | e.message:findi("shamu eku") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/a_grol_baku_seer.lua#L5) Weeee, Shamiku • CastSpell 2063, player.ID |

## I06025

**a sun reaver** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/a_sun_reaver.lua)

NPC candidates 175005, 175003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · 2>4>6>8 | math.random(5)==1 → clist ~= nil → currclient.Class == Class.MONK → qglobals\["monk\_epic"\] == "5" and qglobals\["monk\_epic\_scarlet"\] == nil | spawn2 #Disciple\_of\_Sun · 175179, 0, 0, -1024, 666, 157, 494 • set\_global "monk\_epic\_scarlet", "1", 3, "H2" |

## I06026

**a sun revenant** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/a_sun_revenant.lua)

NPC candidates 175001, 175171, 175056, 175121, 175002, 175048, 175060, 175007, 175188, 175000, 175038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · 2>4>6>8 | math.random(5)==1 → clist ~= nil → currclient.Class == Class.MONK → qglobals\["monk\_epic"\] == "5" and qglobals\["monk\_epic\_scarlet"\] == nil | spawn2 #Disciple\_of\_Sun · 175179, 0, 0, -1024, 666, 157, 494 • set\_global "monk\_epic\_scarlet", "1", 3, "H2" |

## I06020

**Disciple of Sun** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/%2523Disciple_of_Sun.lua)

NPC candidates 175179

**Inputs** · hail \| monk\_epic \| 5 / challenge \| monk\_epic \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "5" and e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/%2523Disciple_of_Sun.lua#L5) \[challenge\] · Disciple, Celestial, Order, challenge, enlighten, pureness, yourself, search · question · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/%2523Disciple_of_Sun.lua#L5) challenge |
| event\_say · 6 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "5" and e.message:findi("challenge") | AddToHateList player, 1 |
| event\_combat · 16 | e.joined | set\_timer "depop", 900 \* 1000 |
| event\_timer · 22 | e.timer=="depop" | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/%2523Disciple_of_Sun.lua#L23) yourself, failed, prove, sight, gone • depop |

## I06021

**Elite Sun Revenant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/Elite_Sun_Revenant.lua)

NPC candidates 175306

See the source for control flow or shared behavior.

## I06022

**Jimmic Adle** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/Jimmic_Adle.lua)

NPC candidates 175181

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 14 | ? #56010 | SummonItem ? #56010 • spawn2 High\_Priest\_Valon · 175308, 0, 0, 1468, -1710, -45, 402 • spawn2 A\_Plasmatic\_Priest · 27129, 0, 0, 1464, -1716, -45, 502 • spawn2 A\_Plasmatic\_Priest · 27129, 0, 0, 1454, -1712, -47, 44 • spawn2 A\_Plasmatic\_Priestess · 27130, 0, 0, 1473, -1692, -47, 374 • spawn2 A\_Plasmatic\_Priestess · 27130, 0, 0, 1451, -1694, -47, 112 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06027

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 4>6 | NPC:Class() == "Wizard" and e.item.ID == 11448 → qglobals\["wiz\_epic"\] == "1" and qglobals\["wiz\_scarlet\_chest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "wiz\_scarlet\_chest", "1", 5, "F" |

## I06023

**The Gem Guardian** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/The_Gem_Guardian.lua)

NPC candidates 175307

**Inputs** · gem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "delay", 2000 |
| event\_timer · - | — | stop\_timer "delay" |
| event\_timer · - | — | set\_proximity NPC.X-18, NPC.X+18, NPC.Y-18, NPC.Y+18, -999999, 999999, true |
| event\_proximity\_say · 17>18 | e.message:findi("gem") → qglobals\["wiz\_epic"\] == "1" | [L19 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/The_Gem_Guardian.lua#L19) important, cauldron, survival, center, sacred • spawn2 Elite\_Sun\_Revenant · 175306, 525410, 0, -334.12, -3.41, -37.06, 20 • depop\_with\_timer |
| event\_proximity\_say · 17>22 | e.message:findi("gem") → otherwise | [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/scarlet/The_Gem_Guardian.lua#L23) Unfortunately, information, sorcerous, student, trusted, friend |

