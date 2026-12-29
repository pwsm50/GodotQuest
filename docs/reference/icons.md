# Icons

Code: `IconExtractor.cs` (converter), `Shared/IconSheets.cs` (sheet layout), `Scripts/UI/GameIcons.cs` (game), `Scripts/Game/Content/Icons.json` (which icon belongs to what).

- The converter's `--icons` reads `uifiles/default` in the EverQuest Legends install and writes PNG sheets to `<assets>\icons`. The install is only read, and no icon is stored in git.
- `SpellsNN.tga` holds the spell icons, 6 by 6, 40 px, counted along the rows from 0. `dragitemN.dds` holds the item icons, 6 by 6, 40 px, counted down the columns from 500. `gemiconsNN.tga` holds 24 px gem icons, which are extracted for macros only.
- Spell icon numbers come from `spells_us.txt` in the install. The install has no item list, so item icon numbers come from the EverQuest Legends wiki.
- `Icons.json` stores the number, the EverQuest name it came from, and how it matched: `exact` (same name), `renamed` (same thing, other wording) or `similar` (borrowed from something close).
- [Class spells](class-spells.md) and items from the [loot tables](loot-tables.md) bring their own icon number and are not in `Icons.json`.
- An ability or item without an entry, or a missing icon folder, falls back to the drawn symbol.
- A pick made by hand (below) wins over `Icons.json`.
- `CAMP_CHECK_ICONS_ONLY=1` with `--self-test` checks every icon, the fallback, and takes pictures of each window.

## Buffs and debuffs

- `GameIcons.Effect` finds the icon of a lasting effect by its id, for every strip: target, player, pet, group and raid. A class spell looks as in the spell book.
- Spells cast by creatures, pets and items have the id `mob:<spell number>`. If a class learns the same spell, they take its icon, with any pick made by hand. The rest come from `SpellIcons.json` (`node tools/build-spell-icons.cjs`), which holds the icon numbers of the TAKP spell table. A few spells without one there borrow from the closest spell.
- Stuns from a bash, Disarm, Sneak and Hide show the icon of the skill, the weakness after a resurrection that of EverQuest's Resurrection Effects.
- A server sends only the id of an effect, and each player's game finds the icon itself. So the wire format does not change.
- `CAMP_CHECK_ICONS_ONLY=effects` with `--self-test` checks this, with stand-in sheets where there are none, `CAMP_CHECK_ONLINE_ONLY=fight` on a server.

## Empty equipment slots

- An empty slot shows an ordinary item in muted grey on dark slate, with a light label of the slot's name in the middle: the cloth set, plain jewelry, a long sword, a shield, a bow and an arrow. The icon numbers are in `GameIcons.SlotIcons`, and the pictures come from the item sheets above.
- `GameIcons.Grey` stretches every icon to the same greys, because some are nearly black and others nearly white.
- The character window and the window with another player's gear use `CharacterSheetUI.EmptySlot`. A worn item takes the place of both picture and name. Without the item sheets the slot shows the faint drawn symbol with the name.
- Everything in an empty slot is at half opacity (`CharacterSheetUI.Dim`). While an item is carried or dragged, the empty slots that it can go to are at full opacity (`ShadeSlots`).
- They are only looks of the player's own game, so nothing about them goes over the network.
- `CAMP_CHECK_INVENTORY_ONLY=slots` checks them, with stand-in sheets where there are none.

## Icons for macros

- The button beside a macro's name opens every icon of this computer (`MacroIconPicker.cs`). It shows on the hotbar, while dragging, in the tooltip and in the list. A macro without one keeps the book and its first letters. A saved macro changes at once, a new one with Save.
- What it offers: all spell, item and gem sheets, the drawn symbols in their eight colors, and the other pictures of EverQuest's windows. `MoreIconExtractor.cs` cuts those out with `--icons` and writes one file each to `<assets>\icons\more`: portraits of creatures and pictures of places from `overseer`, races and classes, guild crests, and the signs on buttons and markers.
- `icons\more\index.json` lists them, and which cells of the sheets hold a picture. Empty cells and exact repetitions are left out. `play.cmd` runs the converter again when this file is missing. Until then the picker shows what is there.
- `GameMacro.Icon` keeps the choice as `spells/12`, `creatures/emperor_crush` or `drawn/flame/2` (with its color). So the names of groups, files and symbols must not change. `GameIcons.Picked` reads it, and gives nothing for an icon that this computer doesn't have.
- The search looks through the names of what uses an icon, or the name of the picture. EverQuest's numbered icons without a use have no name.
- Macros belong to the player's own computer, also on a server, so nothing about their icons goes over the network.
- `CAMP_CHECK_MACROICONS_ONLY=1` with `--self-test` checks this alone, `CAMP_CHECK_ONLINE_ONLY=macros` on a server.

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
