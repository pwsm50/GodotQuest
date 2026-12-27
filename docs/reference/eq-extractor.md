# The EverQuest extractor

`tools/EqExtractor` reads EverQuest's archives and writes zones, creature models, held items and armor textures to `%APPDATA%\CampCheck\eq-assets`, where the game and `tools/CampCheck.Converter` find them. The installation is only read. Nothing it writes belongs in this repository.

It joins the two extractors of the Minecraft project: the one for player races and items (`tools/eq-extractor` there) and EqBulk for zones and creatures, which was only on Paul's computer. LanternExtractor (MIT) does the reading. It is in the `Lantern` folder, with a few changes listed in `VENDORED.txt`.

## Installations

| Folder | What it is | Gives |
| --- | --- | --- |
| `C:\Users\Public\Daybreak Game Company\Installed Games\EverQuest Legends` | The main one, `source` in `manifest.json` | Classic and Kunark zones, most creatures, player races, items, sounds, icons |
| `C:\TAKPv22` | The December 2002 client that Project Quarm uses, TAKP package 2.2 | 74 more zones: Velious, Luclin, Planes of Power, Veksar and Sunset Home |

A zone, creature or item that came from one installation is never replaced by another. Those added later have a `source` of their own in `manifest.json`, and lie in a folder of their own, `quarm`. Doors read their models from the installation of their zone.

## Running it

```powershell
dotnet run --project tools/EqExtractor -c Release -- --eq C:\TAKPv22 --into quarm
```

- `--what zones`, `mobs` or `items` does one kind. `index` only writes `manifest.json` again from what is there.
- `--only kael,akheva` does only those.
- `--part 1/4` does a quarter of the work, so that four can run side by side. Parts leave `manifest.json` alone: run `--what index` once afterward.
- `--assets` writes to another folder, for a try.

The first run with a new `--into` keeps the old list as `manifest.json.before-<name>.bak`. To take the zones out again, put that file back and delete the folder.

## Differences from the old extractors

- Zones through Planes of Power, with their names from `ZoneLines.json`.
- Objects from a zone's second archive, such as `kael_2_obj.s3d`, are placed too.
- An object no longer also places others whose names start the same, such as `tree1` and `tree10`.
- Surfaces with animated vertices, such as banners, stand still. The game does not play that animation, and it made the Plane of Air 1 GB.

The classic and Kunark zones were extracted before these changes and have not been done again.

## Checked

- All 74 zones were extracted and converted for the game without an error.
- `CAMP_CHECK_DOORS_ONLY=models` with `--self-test` finds 645 door models in 139 zones. 10 are missing, 4 of them in the new zones.
- In every new zone the arrival spots of its zone lines and teleporters were tried (`CAMP_CHECK_ZONELINES_ONLY=<zone>`). About 20 have no floor to land on, and in some of them the character falls out of the world: one each in Kael Drakkel, the Plane of Fire and the Plane of Tactics, two in Cobalt Scar and the Plane of Innovation, and most in the Plane of Time. They need fixing before those expansions open.
- The same check fails for Plane of Knowledge portals only because it compares zone names with different capitals, and for doors that need a key.
