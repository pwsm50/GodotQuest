# Zone lines, boats, teleporters and travel spells

Researched 2026-12-27, up to and including Planes of Power. How the game uses this is in [the reference](../../reference/zone-lines.md).

| File | Holds |
| --- | --- |
| [zone-lines.tsv](zone-lines.tsv) | Every zone line: its volume, destination, landing spot and heading |
| [click-teleports.tsv](click-teleports.tsv) | Objects that take the player elsewhere when clicked, such as Plane of Knowledge books |
| [travel-spells.tsv](travel-spells.tsv) | Every teleport, gate and evacuation spell of the player classes |

Coordinates are the server's x, y and z. Headings run from 0 to 511, with 0 along y and 128 along x. "same" keeps the traveller's own value.

## Sources

- **Volumes:** the region trees in the zone files of the local EverQuest install. Volumes marked as references carry a number. Absolute ones carry the destination themselves, with x and y the other way round from the server.
- **Destinations:** the TAKP database of 2026-11-18, which emulates the client of 2002. Its `zone_points.number` is the number in the volume.
- **Cross-check:** the Quarm database of 2026-10-25 has the same destination, within 30 units, for 877 of 881 rows. Three rows had nothing to compare. The fourth is South Qeynos line 22: TAKP leads to the Qeynos Aqueducts and Quarm to North Qeynos. The game follows TAKP.
- These are later databases. No source from March 2000 lists landing spots.

## Volumes without a known destination

| Zone | Line | Note |
| --- | --- | --- |
| `everfrost` | 4 | |
| `oggok` | 0 | High above the zone |
| `hole` | 2 and 6 | Line 2 is at the top, where Paineel's line 4 drops in |
| `nektulos` | own | Names zone 900, which is much later |
| `lakeofillomen` | 2 and 3 | Quarm leads to Veksar, which opened later |
| `skyfire` | 4 | Probably Veeshan's Peak, which TAKP enters by a clicked globe |
| `frontiermtns` | 6 | |
| `stonebrunt` | 2 and 3 | |

## Other findings

- **East Freeport and North Ro.** The database keeps x, but the road lies about 1,047 units further along in one zone than in the other. The game shifts x by that much.
- **Nagafen's Lair, line 4.** Both databases send it to the Qeynos Aqueducts. It is the upper half of a tunnel whose lower half, line 10, leads to Solusek's Eye, so the game sends both there.
- **Plane of Sky.** The volume under the islands has no number. ProjectEQ lists a line 11 at z -2000, and both databases send it to East Freeport.
- **Paineel to the Hole.** Line 4 ends 713 units above the floor. That is a real drop.
- **Zones without local files.** When this was written, most of Velious, Luclin and Planes of Power were not extracted, so their rows come from the database alone. [They are now](../../reference/eq-extractor.md), and 174 volumes in them have a destination here. The tables have not been built again.
- **Rows without a volume.** Boats, scripts and doors use `zone_points` rows too. The table marks them.
- **Clicked teleporters.** Only two door types move the player, 57 and 58. Other doors with a destination in the database do nothing with it, and the table leaves them out. Before Kunark the only ones needed are the Plane of Sky platforms.

## Boats

Stops from the TAKP movement grids, as x, y, z. The piers were read off the collision mesh.

| Route | Boats | Stops |
| --- | --- | --- |
| Freeport and Butcherblock | Siren's Bane, Stormbreaker | `freporte` -1080, -5, -77. `oot` -9185, 225, -20 going out and 7486, -2095, -20 coming back. `butcher` 3300, 1344, -15 |
| Qeynos and Erudin | Sea King, Golden Maiden | `qeynos` 277, 3, -22. `erudsxing` 621, -1780, -22 going out only. `erudnext` -700, 54, 0, offshore. The small boat Sabrina waits at -350, 48, 0 |
| Oasis and Timorous Deep (Kunark) | Barrel Barge, Muckskimmer | `oasis` -870, 876, -4. `timorous` 3344, 7102 |
| Butcherblock and Timorous Deep (Kunark) | Four shuttles, Captain's Skiff | `butcher` 3157, 879. `timorous` -7580, 3620 |
| Timorous Deep and Firiona Vie (Kunark) | Maiden's Voyage | `firiona` 1315, -4565 |
| Timorous Deep and the Overthere (Kunark) | Bloated Belly | `overthere` 2754, 3528 |
| North Ro and Iceclad Ocean (Velious) | Pirate runners' skiff | `nro` -952, 796. `iceclad` -20394, 3929 |
| Within one zone | The Gwenavyne, Gondola, Icebreaker | `halas` 12, -441 to 12, -100. `cabwest` 470, -104 to 891, 266. `iceclad` 231, 5368 to -19033, 4035 |

The boats of the later expansions are not in the game yet.

## Making the tables again

1. Add `doors` and `spells_new` to the list in `docs/research/zone-populations/tools/parse-dump.cjs` and run it on the TAKP dump named in `sources.json` there.
2. Run `node tools/build-zone-lines.cjs <the folder it wrote>`.
