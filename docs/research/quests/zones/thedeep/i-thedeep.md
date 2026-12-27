# The Deep · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[164085](#i07084) · [164100](#i07085) · [164104](#i07086) · [164108](#i07087) · [164118](#i07088) · [A burrower parasite](#i07089) · [ancient thought horror trap](#i07092) · [player](#i07093) · [The](#i07090) · [The Burrower Beast](#i07091)

## I07084

**164085** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/164085.lua)

Empty file. No dialogue inferred.

## I07085

**164100** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/164100.lua)

Empty file. No dialogue inferred.

## I07086

**164104** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/164104.lua)

Empty file. No dialogue inferred.

## I07087

**164108** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/164108.lua)

Empty file. No dialogue inferred.

## I07088

**164118** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/164118.lua)

Empty file. No dialogue inferred.

## I07089

**A burrower parasite** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/A_burrower_parasite.lua)

Empty file. No dialogue inferred.

## I07092

**ancient thought horror trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/ancient_thought_horror_trap.lua)

NPC candidates 164123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 20, NPC.X + 20, NPC.Y - 20, NPC.Y + 20 |
| event\_enter · - | — | spawn2 an\_ancient\_thought\_horror · 164122, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_enter · - | — | depop |

## I07093

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 5 | qglobals\["ranger\_epic"\] == "2" and qglobals\["ranger\_epic\_deep"\] == nil and not el:IsMobSpawnedByNpcTypeID(164123) | unique\_spawn ancient\_thought\_horror\_trap · 164123, 0, 0, 346, -856, -60.5, 0 • set\_global "ranger\_epic\_deep", "1", 2, "H2" |

## I07090

**The** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/The.lua)

Empty file. No dialogue inferred.

## I07091

**The Burrower Beast** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thedeep/The_Burrower_Beast.lua)

Empty file. No dialogue inferred.

