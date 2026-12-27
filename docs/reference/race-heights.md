# Race heights and model scale (0.77.0)

Written for the earlier Minecraft version. For how this game sizes models, see [model sizes](model-sizes.md).

Paul, 0.75.0 Greater Faydark test: "The guard here is the same race as my character. My character is shorter
than he should be in comparison. Let's take a pass to ensure these 2 are exactly the same height. After that,
we need to take another pass at all races to ensure they scale properly, relative to the wood elf. You'll need
to look their heights up."

Paul, 0.76.1 test: "You did fix the height scaling, however, I thought you were going to just increase the
height of the playable races, not bring mobs down to match my character's height. The guard I showed you
earlier was sized proportional to the rest of the zone. Now every playable race and anything else you scaled
like that guard are too small."

## The bugs

- 0.76.0 and earlier: player models were scaled twice: `EqPlayerModels` normalized the model to the human model
  height **and** multiplied by the entity's scale attribute (`Race.scale()` = `eqHeight / 6`). A Wood Elf (5 ft)
  was drawn at about 5/6 of 5/6 human = 1.25 blocks.
- 0.76.0: zone NPCs gained PEQ size scaling at **1 EQ foot = 0.3 blocks**: Guard Brookrock (race 112 Fayguard,
  model `gfm`, PEQ `size` 5.0 ft) dropped from the 1.8 blocks he had before (every zone NPC was normalized to
  1.8 before 0.76.0) to 1.5 blocks, and the Wood Elf player rose from 1.25 to 1.5. The two matched, but both
  were too small next to the zones (Paul: the 1.8-block guard was proportional to Kelethin/GFaydark).
- 0.77.0: one rule for everyone, scaled **up** so a 5-ft Wood Elf / Fayguard is 1.8 blocks again:
  **1 EQ foot = 0.36 blocks**. Relative race and NPC heights are unchanged (EQEmu race table and PEQ
  `npc_types.size`).

## Fix

- **Players** (`EqPlayerModels`): `scale = 1.8 * state.scale / modelHeight(model)`. `state.scale` is the
  entity's `Attributes.SCALE` = `Race.scale()` = `eqHeight / 5` (set by `RaceSize`). The rendered height is
  therefore exactly `1.8 * eqHeight / 5 = eqHeight * 0.36` blocks, and the hitbox/eye height follow the same
  attribute (vanilla player height 1.8 blocks x scale).
- **Zone NPCs** (`EqModelEntity` + `EqModelRenderer`): every zone spawn sets `setHeightFt(npc.size)` from the
  ProjectEQ `npc_types.size` column (EQEmu treats NPC size as height in feet; a missing or zero size falls back
  to 6 ft). `EqModelEntity.BLOCKS_PER_FOOT = 0.36f` sets both the hitbox height (`heightFt * 0.36`) and the
  rendered scale (`heightFt * 0.36 / modelHeight(model)`); the width scales with the height.
- **Guard Brookrock** (race 112 Fayguard, model `gfm`, PEQ size 5.0) and a **Wood Elf player**
  (`Race.WOOD_ELF.eqHeight` 5.0, model `elm`/`elf`) both render at exactly 5 x 0.36 = **1.8 blocks**, with
  hitboxes 1.8 blocks tall. The guard keeps his pre-0.76 height; the player is raised to it.
- `/eqtest` model displays (no EQ height set, `heightFt` 0) still use the model's native proportions normalized
  to 1.8 blocks; they are not zone characters.
- The same rule applies to every zone NPC, so PEQ sizes drive them: humans/citizens 6 ft (2.16 blocks), dwarves
  4 ft (1.44), gnomes 3 ft (1.08), ogres 9 ft (3.24), giants/dragons 20-50 ft.

## Playable race heights (audit)

Heights are in EQ feet. Source: EQEmu's server-side default height table `GetRaceGenderDefaultHeight()` in
`common/races.cpp` (public source: https://raw.githubusercontent.com/EQEmu/EQEmu/master/common/races.cpp).
EQEmu gives the same height to male and female for every playable race. The mod's `Race.eqHeight` values
already matched this table exactly; they are the one source used by rendering, hitbox and model scale.

| Race | EQEmu height (ft) | x Wood Elf | Blocks (0.36/ft) | Lore note (licensed EQ RPG / SOE pages) |
|---|---:|---:|---:|---|
| Wood Elf | 5.0 | 1.00x | 1.80 | "About five feet" |
| Gnome | 3.0 | 0.60x | 1.08 | "Nearly 3½ feet" in lore; EQEmu makes gnomes shortest |
| Halfling | 3.5 | 0.70x | 1.26 | "About three feet" in lore |
| Dwarf | 4.0 | 0.80x | 1.44 | "Just over 4 feet" |
| Dark Elf | 5.0 | 1.00x | 1.80 | "About 5 feet tall" |
| Half Elf | 5.5 | 1.10x | 1.98 | "Between humans and elves" (no number given) |
| Human | 6.0 | 1.20x | 2.16 | "Just under 6 feet" (men slightly taller than women in lore) |
| Erudite | 6.0 | 1.20x | 2.16 | "About six feet" |
| High Elf | 6.0 | 1.20x | 2.16 | Some lore says 5 ft; EQEmu and the Felguard NPC race use 6.0 |
| Iksar | 6.0 | 1.20x | 2.16 | "Same height range as humans" |
| Barbarian | 7.0 | 1.40x | 2.52 | "Nearly 7 feet tall" |
| Vah Shir | 7.0 | 1.40x | 2.52 | "As tall as Barbarians" in SOE text; one licensed book says human-sized |
| Troll | 8.0 | 1.60x | 2.88 | "Slightly more than 8 feet"; classic manual: 2 ft shorter than ogres |
| Ogre | 9.0 | 1.80x | 3.24 | "About 8½ feet" in lore; EQEmu and the classic manual's 2-ft gap give 9.0 |

Guard races: **112 Fayguard** (Kelethin/Felwithe Wood Elf guards, models `gfm`/`gff`) uses the Wood Elf default
5.0 ft in EQEmu; **106 Felguard** (High Elf guards) uses the High Elf default 6.0 ft. PEQ `npc_types.size`
gives the same numbers for them (Guard Brookrock = 5.0), so the NPC size rule matches the race table. Only
55 of GFaydark's guard-like NPCs have sizes 2.0/5.0/6.0 ft; the 5-ft ones (Fayguard) are now 1.8 blocks.

## Judgment calls (0.77.0)

- **Absolute scale 0.36 blocks/ft**, chosen so a 5-ft race is 1.8 blocks: this restores the pre-0.76.0 guard
  size Paul called proportional to the zones and raises the Wood Elf player to it (instead of shrinking the
  guard to 1.5). Relative heights stay exactly the EQEmu table / PEQ size ratios.
- EQ zone geometry itself is built at 0.3048 blocks per EQ foot (1 EQ unit = 1 foot = 0.3048 blocks), so at
  0.36 blocks/ft characters stand about 18% taller than the raw zone scale; this matches the old 1.8-block
  guard look Paul approved and keeps Kelethin walkways readable. If he wants characters larger or smaller
  later, change only `EqModelEntity.BLOCKS_PER_FOOT` and `Race.scale()` (`eqHeight / (BLOCKS_PER_FOOT / 0.3)`).
- Consequence: 6-ft races are 2.16 blocks tall, taller than a 2-block vanilla doorway (ogres 3.24, trolls 2.88).
  EQ zones have their own larger doorways; vanilla structures will feel low for humans and worse for big races.
  This follows from Paul's "every playable race too small" note.
- NPC heights come from each NPC's PEQ `size`, not from its race, so intentionally oversized or tiny NPCs keep
  their PEQ height (2-ft and 6-ft guard variants included); rendering normalizes each model to the target
  height, so model-to-model small differences do not break the "same race = same height" rule.
- Male and female heights are equal (EQEmu has no gender split; lore only says human women tend to be slightly
  shorter).
- Use the EQEmu table where lore has no number or conflicts (High Elf 5 vs 6, Vah Shir 6 vs 7, gnome vs
  halfling order).

Sources: EQEmu `common/races.cpp`; EQEmu race list https://docs.eqemu.dev/server/npc/race-list; Project 1999
wiki race pages (Wood Elf, Troll, Iksar, Fayguard, Felguard); SOE race pages and the 2002 EQ RPG Player's
Handbook race chapters archived at libraryoferudin.com.
