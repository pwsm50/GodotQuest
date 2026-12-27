# Where doors, levers and lifts are

Researched 2026-12-27, up to and including Planes of Power. The full list is in [zones.md](zones.md).

## What the game had

Nothing: no doors, levers or lifts in any zone. The zone files do not contain them, because EverQuest's server places them, and the asset extractor only keeps what the zone files place.

## What it should have

5,843 objects in 156 zones.

| | Classic | All zones up to Planes of Power |
| --- | --- | --- |
| Doors | 1,459 | 3,296 |
| Levers and switches | 27 | 144 |
| Lifts | 5 | 9 |
| Clickable teleporters | 30 | 334 |
| Traps | 20 | 23 |
| Spinning objects | 66 | 94 |
| Scenery | 166 | 617 |
| Invisible | 260 | 1,326 |

Lifts that carry the player are in Greater Faydark (3), Paineel, the City of Mist, Castle of Mistmoore, Acrylia Caverns, Echo Caverns and the Plane of Knowledge.

EverQuest Legends has no old-style object files for Velious, Luclin and most Planes of Power zones. Since 2026-12-27 they come from [a second installation](../../reference/eq-extractor.md). All door models are in one of the two, except the gate and tower of a much later Arena, which are marked `outOfEra`. A few are in unusual files: notice boards and crates among the held items (`gequip.s3d`), the ship in Butcherblock among the creatures, and two doors of the Plane of Earth in its other half.

## Source

- **Places, keys, links and times:** the `doors` table of the TAKP (EQMacEmu) database, dump `alkabor_2026-11-18`, the same as for the zone populations. It is a later reconstruction. No list from 1999 or 2000 was found.
- **Models, textures and sounds:** the player's own EverQuest installation, `<zone>_obj.s3d` and `snd*.pfs`.
- **How each open type moves:** the [EQEmu documentation](https://docs.eqemu.io/server/zones/door-open-types/) and [EQWOWConverter](https://github.com/NathanHandley/EQWOWConverter), which also lists the sounds.
- **What a click does:** [zone/doors.cpp](https://github.com/EQMacEmu/Server/blob/main/zone/doors.cpp) of EQMacEmu.

## What was checked against the zone files

- **Heading:** closed doors fit their doorways in seven zones when they turn counterclockwise by heading/512, seen from above.
- **Swing:** types 0 to 2 opened counterclockwise met a wall in 0 of 317 cases, and the other way in 308. Types 5 to 7 are the mirror image, 0 of 109.
- **Slide:** type 15 slides toward the side that has room in 6 of 6 cases.
- **Lifts:** in the game, all three Kelethin lifts and Paineel's carry the player both ways and meet a floor to walk onto at both ends. The other lifts have not been ridden yet.

## Columns in zones.md

- **Levers** also counts switches. **Traps** are spears, pendulums and falling blocks. **Spinning** is windmills and the like.
- **Teleporters** are clicked and take the player elsewhere, often to another zone.
- **Scenery** cannot be used. **Invisible** objects are placeholders of the server and are not drawn.
- **Not in this era** was added later than March 2000, or later than the opening of the zone's own expansion. Most are Plane of Knowledge books.
