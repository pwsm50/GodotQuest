# Model sizes

How big each creature and player is drawn. The code is in `Scripts/World/Animations/EqModelSizes.cs`.

## The rule

EverQuest draws a model at **its own geometry × size / 5**. A creature's size is not its height: a size 6 human is 6 feet tall, and a size 6 rat with the same number is knee high because the rat's model is small.

One model unit at size 5 is as long as one unit of the zone, **0.3048 m**. A standing human man (6.71 units, size 6) is 2.45 m and a wood elf man (size 5) is 2.05 m, against walls and doors of the same scale. Paul chose this on 2026-12-28. Until then everybody was 12% smaller, from the earlier rule of 0.36 m a foot.

| Model | Size | Height | Longest side |
| --- | --- | --- | --- |
| Lord Nagafen, Lady Vox | fixed | 11.0 m | 24.3 m |
| Hill giant | 24 | 9.9 m | |
| Cazic Thule | 40 | 17.5 m | |
| Treant | 20 | 9 to 10 m | |
| Alligator | 6 | 0.2 m | 2.4 m |
| Wolf | 4 | 0.7 m | 1.7 m |
| Rat | 2 | 0.2 m | 0.8 m |

- **Old dragons ignore their size.** Nagafen, Vox and wurms are always drawn at their full geometry. The size 6 in the creature data is a placeholder, and reading it as 6 feet is what once made both dragons as tall as a person.
- **The tiger and the genderless wolf** are drawn at 0.45 of what their size says.
- **Women of most races are about 9% shorter than men**, because their models are. Halflings, gnomes and dwarves hardly differ, and ogre women are taller.
- **Flyers hang in the air.** Every model has its feet about 3.1 units below its origin. One whose idle pose stays above that, such as a bat, wisp or drake, keeps that distance and hovers. Models that stand are placed on the ground by their lowest point. The small wolf (`woe`: black wolves, young coyotes) has its feet only 2.1 units below its origin and hung in the air like a flyer until 2026-12-30. It is listed in `Walkers`. Its death clip falls to the usual 3.1 units, so its corpse is raised by the difference while it falls (`CorpseOrigin`), or it would lie in the ground. The other models in that range that were looked at, such as gargoyles, ghosts and vampires, really float.
- **The player's body is lower than the model.** `PlayerController.BodyShare` is 0.88, so walls and ceilings stop the same body as before the change, and a tall head may brush a lintel. EverQuest's body is lower still, about three quarters of the model.
- The converter's table still says 0.36 m. Only the crowd of the benchmark uses it, and a change there prepares every zone anew.

## Sources

The rule is read from an emulator's server code (EQMacEmu `zone/mob.cpp`: `CalcZOffset`, `CalcModelSize`), which copies the 2002 client: feet at `size / 5 × 3.125`, 20 units for the old dragons whatever their size, and 0.45 for the tiger and wolf. The models confirm it: nearly all of them have their feet at -3.0 to -3.3 units, and the dragon at -19.8. Creature sizes come from the same later database as the [zone populations](zone-populations.md). None of this is a source from 2000.

The client itself (`eqgame.exe` of 2002) agrees: it scales a model by size × 0.2 and keeps the origin 3.125 units times that above the ground, in the zone's own units.

A screenshot confirms it. [Emperor Crush's tower](https://everquest.allakhazam.com/scenery/crushbone-emperor.jpg) was drawn again with the real map and models. The camera was worked out from 11 corners of the walls alone, to within 3 pixels. Ambassador DVinn, size 5, is 223 pixels tall in the original, 197 at the old scale and 223 at this one.

## The size table

`Scripts/Game/Content/ModelSizes.json` holds each model's height, lowest point and longest side. Reach, line of sight and splashes use it. It is generated from the local EverQuest files:

```
node tools/measure-models.cjs
```

## Corrected models

EverQuest's own race table (`racedata.txt`) showed some creatures used the wrong model:

- Evil eyes and gazers were the Eye of Zomm's plain sphere. They are beholders now.
- The Eye of Veeshan was the same sphere and is a fay drake now. The fae drakes of the Faydarks use the smaller drixie model.
- Kerrans of Kerra Isle and Erud's Crossing use the classic cat people model.
- Female wolves have their own model.
- Qeynos citizens and imps used copies without animations. They use the ones that move.

Unsure: the thought bleeders (race 108, Eye of Zomm) keep the eye with tendrils. Their own model is a sphere whose scale was lost in extraction.

## Checks

`CAMP_CHECK_SIZES=permafrost,soldungb` with the self-test compares every body in those zones with the table and the ground. With a display it also saves pictures to `BenchmarkResults/visual`: the boss beside the player, or rows of races and creatures in an open zone such as `southkarana`. The normal self-test checks the rule, all twelve races and that every creature's model is measured.

`CAMP_CHECK_FEEL_ONLY=footing`, and `CAMP_CHECK_ONLINE_ONLY=footing` on a server, measure the small wolf standing and lying dead.

## Heads

EverQuest lists a head for each creature beside its body texture (`helmtexture` in the TAKP data, `h` in the population files). The extractor writes head 1 as `<code>_00.gltf`, head 2 as `_01` and so on. Giants: 0 cyclops, 1 fire, 2 hill, 3 ice, 4 sand. The ice giants of Everfrost and Permafrost use this old model. The frost giants with a model of their own came with Velious and are not in the game. Playable races use those files for robes and helmets instead, so townspeople still show their bare heads.
