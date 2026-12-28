# Icons

Code: `IconExtractor.cs` (converter), `Shared/IconSheets.cs` (sheet layout), `Scripts/UI/GameIcons.cs` (game), `Scripts/Game/Content/Icons.json` (which icon belongs to what).

- The converter's `--icons` reads `uifiles/default` in the EverQuest Legends install and writes PNG sheets to `<assets>\icons`. The install is only read, and no icon is stored in git.
- `SpellsNN.tga` holds the spell icons, 6 by 6, 40 px, counted along the rows from 0. `dragitemN.dds` holds the item icons, 6 by 6, 40 px, counted down the columns from 500. `gemiconsNN.tga` holds 24 px gem icons, which are extracted but not used yet.
- Spell icon numbers come from `spells_us.txt` in the install. The install has no item list, so item icon numbers come from the EverQuest Legends wiki.
- `Icons.json` stores the number, the EverQuest name it came from, and how it matched: `exact` (same name), `renamed` (same thing, other wording) or `similar` (borrowed from something close).
- [Class spells](class-spells.md) and items from the [loot tables](loot-tables.md) bring their own icon number and are not in `Icons.json`.
- An ability or item without an entry, or a missing icon folder, falls back to the drawn symbol.
- A pick made by hand (below) wins over `Icons.json`.
- `CAMP_CHECK_ICONS_ONLY=1` with `--self-test` checks every icon, the fallback, and takes pictures of each window.

## Empty equipment slots

- The 18 carved stone pictures come from the older client (TAKP/Project Quarm): the `A_Inv...` entries of `EQUI_Animations.xml`, cut from `window_pieces02.tga`. EverQuest Legends has the slots' names in the same places instead of pictures, so it is passed over.
- The converter's `--slot-art` writes them side by side to `<assets>\icons\slots.png`, in the order of `SlotArt.Names`. `run.ps1` runs it when the file is missing, and so does the setup on other computers.
- The character window and the window with another player's gear show them, made 1.7 times brighter (`GameIcons.Slot`). Without the file the faint drawn symbols stay.
- They are only looks of the player's own game, so nothing about them goes over the network.
- `CAMP_CHECK_INVENTORY_ONLY=slots` checks them, with stand-in pictures where there are none.

## Picking icons by hand

Turn on debug mode in the Escape menu, then choose Pick icons in the debug window (F8). The Missing, Borrowed, Picked and All tabs list every spell, song, ability and item by name. Clicking an icon on the right gives it to the selected entry and saves at once. Abilities or items with the same name share a pick. Clicking the icon that a borrowed entry already has confirms it.

Picks are written to `%APPDATA%\CampCheck\icon-choices.json`, outside the project, with the previous version next to it as `.bak`. `CAMPCHECK_ICON_CHOICES` points to another file. Each entry holds the name, the picked icon as `<sheet family>/<number>`, what it had before and the time. The game shows picks whether or not debug mode is on.

To make picks permanent, copy them into `Icons.json`, then remove them from the choices file. `Icons.json` only holds a number, and reads it from the spell sheets for abilities and the item sheets for items. A pick from the other family needs that format extended first.

`CAMP_CHECK_DEBUGTOOLS_ONLY=1` with `--self-test` checks the picker and Use all abilities, on a temporary choices file.

## Borrowed icons (`similar`)

Spells: Minor Warding uses Holy Armor. Spirit Dart uses Strike. Agility of the Wolf uses Feet like Cat. Malise uses Malaisement. Spirit Wolf uses Companion Spirit. Shock of Frost uses Shock of Ice. Ice Bolt uses Frost Bolt. Enchant Animation uses Juli's Animation.

Items: all Silk armor uses Raw Silk, and all Scale armor uses Ruined Scaled. Chainmail sleeves, leggings and boots use Ringmail. Most planar belts, and the Crafted belt, use a Bronze Girdle, Raw Silk Sash, Chainmail Skirt or Leather Belt, and the planar monk helm uses a Leather Skullcap. Copper Collar uses Bronze Collar, Linen Mask uses Cloth Veil, Bone Earring uses Fishbone Earring, Rusty Quarterstaff uses Worn Great Staff, Hand Wraps uses Bandages, Runed Mace and Fine Steel Mace use Mace, Fine Steel Battle Axe uses Battle Axe, Fine Steel Long Bow uses Longbow, Field Pouch uses Belt Pouch, Hide Scrap uses Low Quality Wolf Skin and Worn Token uses Token of Mastery.

Skills: Taunt, Kick, Bash, Disarm, Track, Mend, Round Kick, Tiger Claw, Flying Kick, Eagle Strike, Melody, Backstab, Sneak, Hide, Pick Pocket and Evade have the spell icons that Paul picked. Slam, Intimidation, Dragon Punch and Ranged Attack have suggestions. EverQuest's skills have no icon of their own.

## Skills with a drawn symbol

Fishing, Forage, Sense Traps, Disarm Traps, Bind Wound, Sense Heading, Beg, and a few alternate abilities.
