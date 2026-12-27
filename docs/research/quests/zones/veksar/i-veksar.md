# Veksar · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a bloodgill shaman](#i07759) · [a bloodgill warrior](#i07756) · [a bloodgill warrior](#i07760) · [a raging bloodgill goblin](#i07757) · [Decaying Lord Galuk Drek](#i07758) · [player](#i07761) · [Spirit of Garudon](#i07755)

## I07759

**a bloodgill shaman** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/a_bloodgill_shaman.lua)

Empty file. No dialogue inferred.

## I07756

**a bloodgill warrior** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/%2523a_bloodgill_warrior.lua)

Empty file. No dialogue inferred.

## I07760

**a bloodgill warrior** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/a_bloodgill_warrior.lua)

Empty file. No dialogue inferred.

## I07757

**a raging bloodgill goblin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/%2523a_raging_bloodgill_goblin.lua)

Empty file. No dialogue inferred.

## I07758

**Decaying Lord Galuk Drek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/Decaying_Lord_Galuk_Drek.lua)

NPC candidates 109906

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 4472, NPC.HateRandom.ID • set\_timer "ae", 120000 |
| event\_timer · 9 | e.timer=="ae" | CastSpell 4472, NPC.HateRandom.ID |

## I07761

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 8>9 | qglobals\["warrior\_epic\_veksar"\] == "1" → qglobals\["warrior\_epic\_gulak"\] == "1" | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/player.lua#L10) Decaying, Lord, Galuk, Drek, hour, left, less |
| event\_enter\_zone · 8>11 | qglobals\["warrior\_epic\_veksar"\] == "1" → otherwise | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/player.lua#L12) Decaying, Lord, Galuk, Drek, presence, waiting, sensed, he's • set\_global "warrior\_epic\_gulak", "1", 3, "H1" • spawn2 Decaying\_Lord\_Galuk\_Drek · 109906, 0, 0, -437, 291, -22.9, 356 |
| event\_enter\_zone · 18 | qglobals\["ranger\_epic"\] == "1" and qglobals\["ranger\_epic\_veks"\] == nil and not el:IsMobSpawnedByNpcTypeID(109907) | unique\_spawn an\_asteatotic\_highborn · 109907, 0, 0, -347.25, -549.5, -17.15, 468 • set\_global "ranger\_epic\_veks", "1", 2, "H2" |

## I07755

**Spirit of Garudon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/veksar/%2523Spirit_of_Garudon.lua)

Empty file. No dialogue inferred.

