# Plane of Disease · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A gargantuan arachnae](#i04539) · [A Planar Projection](#i04538) · [an arachnae maleveler](#i04541) · [Aramin the Spider Guardian](#i04535) · [Grimror Plaguebringer](#i04540) · [Grummus](#i04536) · [player](#i04542) · [Rallius Rattican](#i04537)

## I04539

**A gargantuan arachnae** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/podisease/A_gargantuan_arachnae.lua)

NPC candidates 205161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'adds', 60 \* 1000 |
| event\_timer · 6 | e.timer == 'adds' | spawn2 a\_bubonian\_cronie · 205162, 0, 0, 108, -3384, -220, 357 • stop\_timer 'adds' |

## I04538

**A Planar Projection** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/podisease/A_Planar_Projection.lua)

Empty file. No dialogue inferred.

## I04541

**an arachnae maleveler** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/podisease/an_arachnae_maleveler.lua)

Empty file. No dialogue inferred.

## I04535

**Aramin the Spider Guardian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/podisease/%2523Aramin_the_Spider_Guardian.lua)

Empty file. No dialogue inferred.

## I04540

**Grimror Plaguebringer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/podisease/Grimror_Plaguebringer.lua)

Empty file. No dialogue inferred.

## I04536

**Grummus** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/podisease/%2523Grummus.lua)

NPC candidates 205091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 10 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 10>15 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · 202366, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04542

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/podisease/player.lua)

Empty file. No dialogue inferred.

## I04537

**Rallius Rattican** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/podisease/%2523Rallius_Rattican.lua)

NPC candidates 205134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "spider", 2 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "spider" • stop\_timer "spiders" |
| event\_timer · 11 | e.timer == "spider" | spawn2 A\_gargantuan\_arachnae · 205161, 0, 0, 108, -3384, -220, 357 • spawn2 A\_gargantuan\_arachnae · 205161, 0, 0, 108, -3384, -220, 357 • stop\_timer "spider" • set\_timer "spiders", 300 \* 1000 |
| event\_timer · 16 | e.timer == "spiders" | spawn2 A\_gargantuan\_arachnae · 205161, 0, 0, 108, -3384, -220, 357 • spawn2 A\_gargantuan\_arachnae · 205161, 0, 0, 108, -3384, -220, 357 • stop\_timer "spiders" • set\_timer "spiders", 300 \* 1000 |
| event\_death\_complete · - | — | depop\_all 205161 |
| event\_death\_complete · - | — | depop\_all 205162 |

