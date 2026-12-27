# Icons

Code: `IconExtractor.cs` (converter), `Shared/IconSheets.cs` (sheet layout), `Scripts/UI/GameIcons.cs` (game), `Scripts/Game/Content/Icons.json` (which icon belongs to what).

- The converter's `--icons` reads `uifiles/default` in the EverQuest Legends install and writes PNG sheets to `<assets>\icons`. The install is only read, and no icon is stored in git.
- `SpellsNN.tga` holds the spell icons, 6 by 6, 40 px, counted along the rows from 0. `dragitemN.dds` holds the item icons, 6 by 6, 40 px, counted down the columns from 500. `gemiconsNN.tga` holds 24 px gem icons, which are extracted but not used yet.
- Spell icon numbers come from `spells_us.txt` in the install. The install has no item list, so item icon numbers come from the EverQuest Legends wiki.
- `Icons.json` stores the number, the EverQuest name it came from, and how it matched: `exact` (same name), `renamed` (same thing, other wording) or `similar` (borrowed from something close).
- An ability or item without an entry, or a missing icon folder, falls back to the drawn symbol.
- `CAMP_CHECK_ICONS_ONLY=1` with `--self-test` checks every icon, the fallback, and takes pictures of each window.

## Borrowed icons (`similar`)

Spells: Minor Warding uses Holy Armor. Divine Wrath and Holy Cleansing use Smite. Blessing of Holy Might uses Divine Might. Greater Lifetap (shadow knight and necromancer) uses Lifetap. Spirit Dart uses Strike. Agility of the Wolf uses Feet like Cat. Malise uses Malaisement. Spirit Wolf uses Companion Spirit. Eradicate Undead uses Banish Undead. Shock of Frost uses Shock of Ice. Ice Bolt uses Frost Bolt. Enchant Animation uses Juli's Animation. Blast of Flame uses Shock of Flame. Swiftness uses Swift Like the Wind.

Items: all Silk armor uses Raw Silk, and all Scale armor uses Ruined Scaled. Chainmail sleeves, leggings and boots use Ringmail. Most planar belts, and the Crafted belt, use a Bronze Girdle, Raw Silk Sash, Chainmail Skirt or Leather Belt, and the planar monk helm uses a Leather Skullcap. Copper Collar uses Bronze Collar, Linen Mask uses Cloth Veil, Bone Earring uses Fishbone Earring, Rusty Quarterstaff uses Worn Great Staff, Hand Wraps uses Bandages, Runed Mace and Fine Steel Mace use Mace, Fine Steel Battle Axe uses Battle Axe, Fine Steel Long Bow uses Longbow, Field Pouch uses Belt Pouch, Hide Scrap uses Low Quality Wolf Skin and Worn Token uses Token of Mastery.

## Skills with a drawn symbol

No player spell was found for these, so they were not given one: Taunt, Kick, Bash, Disarm, Defensive Stance, Track, Mend, Round Kick, Tiger Claw, Flying Kick, Eagle Strike, Melody, Backstab, Sneak, Hide, Pick Pocket, Evade and Poison Blade. Several belong to more than one class, which makes 25 entries.
