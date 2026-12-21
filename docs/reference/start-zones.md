# Starting zones by race and class

Where a new character starts, per race and class, from the public ProjectEQ database dump
(peq-dump 2026-08-29, db.eqemu.dev; tables `start_zones` and `zone`). This is public server data, not EQ client files.
Data: `src/main/resources/data/rpgmmo/eq/start_zones.json` (14 races x 14 classes = 196 entries).
Regenerate: `python3 tools/eq_start_zones/extract_start_zones.py --peq /tmp/peq.zip --out src/main/resources/data/rpgmmo/eq/start_zones.json`.
Coordinates are PEQ `start_zones` x, y, z in EQ game/server order (same as `spawn2` and `zone_points`); heading is in EQ
units (512 per turn). The JSON has an optional short `note` where the choice was a fallback or judgment call.

## Rules

- Only zones with a dimension (`data/rpgmmo/dimension/zone/*.json`) are used; revamp zones (`freeportwest`,
  `freeporteast`, `commonlands`...) and zones without one are dropped.
- The mod has no deity. PEQ has several `start_zones` rows per race + class (one per deity, plus revamp rows), so one
  canonical classic start was chosen per pair from the classic-zone rows.
- A race + class combo that did not exist in classic EQ (for example human shaman, half elf cleric, erudite warrior,
  wood elf cleric, gnome ranger) uses the race's default start spot and carries a note saying so.
- Vah Shir: their real start zone, Shar Vahl (`sharvahl`), has no dimension (the dimensions are Classic + Kunark only),
  so every Vah Shir class falls back to South Qeynos (`qeynos`, -510, 57, 31.75, the Qeynos row used by humans).

## Race / class -> zone

| Race | Class -> zone (spot classes) | Default spot for other classes |
|---|---|---|
| Human | WARRIOR, BARD, CLERIC, PALADIN -> Freeport (`freportw`, `freportn`); SHADOW_KNIGHT, ROGUE, NECROMANCER -> East Freeport (`freporte`); WIZARD, MAGICIAN, ENCHANTER -> West Freeport (`freportw`); RANGER, DRUID -> Surefall Glade (`qrg`); MONK -> North Qeynos (`qeynos2`) | West Freeport (`freportw` -42, -309) |
| Barbarian | WARRIOR, ROGUE, SHAMAN -> Halas (`halas`) | Halas (`halas` warrior spot) |
| Erudite | CLERIC, PALADIN -> Erudin (`erudnext`); SHADOW_KNIGHT, NECROMANCER -> Paineel (`paineel`); WIZARD, MAGICIAN, ENCHANTER -> Erudin palace (`erudnint`) | Erudin (`erudnext` cleric spot) |
| Wood Elf | WARRIOR, RANGER, DRUID, BARD, ROGUE -> Greater Faydark (`gfaydark`, Kelethin) | Greater Faydark (`gfaydark` warrior spot) |
| High Elf | CLERIC, PALADIN -> Felwithe (`felwithea`); WIZARD, MAGICIAN, ENCHANTER -> Felwithe (`felwitheb`) | Felwithe (`felwithea` cleric spot) |
| Dark Elf | WARRIOR, WIZARD, MAGICIAN, ENCHANTER -> Neriak (`neriakb`); CLERIC, SHADOW_KNIGHT, ROGUE, NECROMANCER -> Neriak (`neriakc`) | Neriak (`neriakb` warrior spot) |
| Half Elf | WARRIOR -> West Freeport (`freportw`), PALADIN, BARD -> North Freeport (`freportn`), ROGUE -> East Freeport (`freporte`); RANGER, DRUID -> Surefall Glade (`qrg`) | West Freeport (`freportw` warrior spot) |
| Dwarf | WARRIOR -> Kaladim (`kaladima`); CLERIC, PALADIN, ROGUE -> Kaladim (`kaladimb`) | Kaladim (`kaladima` warrior spot) |
| Troll | WARRIOR, CLERIC, PALADIN, SHADOW_KNIGHT, SHAMAN, WIZARD -> Grobb (`grobb`) | Grobb (`grobb` warrior spot) |
| Ogre | WARRIOR, SHADOW_KNIGHT, SHAMAN -> Oggok (`oggok`) | Oggok (`oggok` warrior spot) |
| Halfling | WARRIOR, CLERIC, PALADIN, RANGER, DRUID, ROGUE -> Rivervale (`rivervale`) | Rivervale (`rivervale` warrior spot) |
| Gnome | WARRIOR, CLERIC, PALADIN, SHADOW_KNIGHT, ROGUE, NECROMANCER, WIZARD, MAGICIAN, ENCHANTER -> Ak'Anon (`akanon`) | Ak'Anon (`akanon` warrior spot) |
| Iksar | WARRIOR, SHADOW_KNIGHT, MONK, SHAMAN -> East Cabilis (`cabeast`); NECROMANCER -> West Cabilis (`cabwest`) | East Cabilis (`cabeast` warrior spot) |
| Vah Shir | none (see Vah Shir rule) | South Qeynos (`qeynos` -510, 57, 31.75) |

## Judgment calls (for Paul)

- **Freeport for Humans and Half Elves:** PEQ offers Freeport, Qeynos/Erudin and Surefall Glade rows by deity. Picked
  Freeport for the Freeport-capable classes, North Qeynos for the Human Monk (PEQ's agnostic monk start), and Surefall
  Glade for Human and Half Elf Ranger/Druid. Notes on each entry say which classic city was picked.
- **Human Cleric/Paladin** are North Freeport, not Qeynos; **Human Shadow Knight/Rogue/Necromancer** are East Freeport,
  **Wizard/Magician/Enchanter** West Freeport (all from PEQ rows for those combos).
- **Erudite Cleric/Paladin:** PEQ has two Erudin (`erudnext`) spots for each; picked one and noted it. Paineel is used
  for Shadow Knight and Necromancer.
- **Troll Warrior and Shaman:** PEQ has two Grobb spots; picked the one with the most deity rows.
- **Unsupported race/class combos:** all 14x14 pairs are filled (the mod lets any race pick any class). Pairs with no
  EQ start row use the race default above and say so in `note`.
- **Iksar** start in Cabilis (Kunark), as in EQ. **Vah Shir** fall back to South Qeynos as noted.
