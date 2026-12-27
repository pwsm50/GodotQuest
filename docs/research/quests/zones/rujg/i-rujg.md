# rujg · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Crispen Koloff](#i06002) · [player](#i06003) · [script init](#i06004)

## I06002

**Crispen Koloff** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua)

NPC candidates 260000

**Inputs** · hail / news / worst of it / there's more / last of it

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi('hail') | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L6) \[news news\] · Nevlen, Since, disturbing, difficult, skulking, treasure, arrived · directions · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L6) news |
| event\_say · 7 | e.message:findi('news') | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L8) \[worst of it worst of it\] · reinforcements, increase, treasure, protect, someone · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L8) worst |
| event\_say · 9 | e.message:findi('worst of it') | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L10) \[There's more There's more\] · They've, There's, experimenting, researchers, different, extracted, ferocious · request · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L10) There's |
| event\_say · 11 | e.message:findi("there's more") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L12) \[last of it last of it\] · Indeed, You're, Hopefully, That's, contaminated, researchers, extracting, creatures, mutations · hunt, directions · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L12) last |
| event\_say · 13 | e.message:findi('last of it') | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/Crispen_Koloff.lua#L14) Hopefully, researchers, unhindered, creations, problems, requires · hunt, directions |

## I06003

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/player.lua)

See the source for control flow or shared behavior.

## I06004

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rujg/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'rujg' |

