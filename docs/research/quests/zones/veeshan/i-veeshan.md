# Veeshan's Peak · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[108040](#i07747) · [108043](#i07748) · [108047](#i07749) · [108048](#i07750) · [108050](#i07751) · [108053](#i07752) · [player](#i07754) · [Vrabbit Xloren](#i07753)

## I07747

**108040** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/108040.lua)

Empty file. No dialogue inferred.

## I07748

**108043** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/108043.lua)

Empty file. No dialogue inferred.

## I07749

**108047** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/108047.lua)

Empty file. No dialogue inferred.

## I07750

**108048** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/108048.lua)

Empty file. No dialogue inferred.

## I07751

**108050** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/108050.lua)

Empty file. No dialogue inferred.

## I07752

**108053** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/108053.lua)

Empty file. No dialogue inferred.

## I07754

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 29 | dragons\_up == 0 | [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/player.lua#L30) door, open |
| event\_click\_door · 33 | otherwise | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/player.lua#L34) Phara, Dar, placed, remove, door, seal |

## I07753

**Vrabbit Xloren** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/Vrabbit_Xloren.lua)

NPC candidates 108052

**Inputs** · hail / see Phara Dar / loyal servant / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/Vrabbit_Xloren.lua#L6) \[see Phara Dar\] · Peak, Phara, Dar, outlanders, business, possibly, yourself, amazing · directions, question |
| event\_say · 7 | e.message:findi("see Phara Dar") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/Vrabbit_Xloren.lua#L8) \[loyal servant\] · Interesting, Phara, Ring, Scale, inhabitants, instructed, business, friendly, powerful · question |
| event\_say · 9 | e.message:findi("loyal servant") and player:GetFaction(NPC) == 1 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/Vrabbit_Xloren.lua#L10) translocate, master's, servant, loyal, ready |
| event\_say · 11>12 | e.message:findi("ready") → player:GetFaction(NPC) == 1 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/Vrabbit_Xloren.lua#L13) See source |
| event\_say · 11>15 | e.message:findi("ready") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veeshan/Vrabbit_Xloren.lua#L16) outlander, loyalty, prove, trust, feel · standing |

