# The EverQuest extractor

`tools/EqExtractor` reads EverQuest's archives and writes zones, creature models, held items and armor textures to `eq-files\eq-assets` in the project (see [where the files are](packaging.md#where-the-files-are)), where the game and `tools/CampCheck.Converter` find them. The installation is only read. Nothing it writes belongs in this repository.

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
- `--what held` writes only the held items, to the folder `held`, and leaves `manifest.json` alone. The game takes an item from there before any other place. `run.cmd` does this once by itself.
- `--only kael,akheva` does only those.
- `--part 1/4` does a quarter of the work, so that four can run side by side. Parts leave `manifest.json` alone: run `--what index` once afterward.
- `--resume` skips archives that an interrupted run had finished. The game uses it for its [first launch](packaging.md#the-first-launch).
- `--assets` writes to another folder, for a try.

The first run with a new `--into` keeps the old list as `manifest.json.before-<name>.bak`. To take the zones out again, put that file back and delete the folder.

## Differences from the old extractors

- Zones through Planes of Power, with their names from `ZoneLines.json`.
- Objects from a zone's second archive, such as `kael_2_obj.s3d`, are placed too.
- An object no longer also places others whose names start the same, such as `tree1` and `tree10`.
- Surfaces with animated vertices, such as banners, stand still. The game does not play that animation, and it made the Plane of Air 1 GB.

The classic and Kunark zones were extracted before these changes and have not been done again.

### Objects placed twice

In 84 of those older zones 3,822 objects stood where another one belongs, because of the third point above. In Crushbone four green banners (`orcflag`) each had a red `orcflag2` in the same spot, and the two flickered through each other. Players also bumped into the extras.

The converter leaves them out, from the picture and from the walls (`DoubledObjects.cs`). EverQuest's own list, `object_instances.txt`, says what stands where. An object is an extra only if the list doesn't have it there, but does have one there whose name is the start of its own, and that one stands there too. Zones prepared earlier count as out of date (cache version 4), so each is prepared again the first time somebody goes there. A server started with "Host a server" or `server.cmd` prepares its zones again by itself after an update, if its computer has the game's files. One that only got a copied `world` folder says in its window that the folder has to be made and copied again. Creatures find their ways on the same walls, so they don't walk around the extras either.

One red banner in Crushbone stays, at its own spot: EverQuest has it there.

### Lamps and their flames

Until 2026-12-28 a zone lost every object whose meshes hang on a whole skeleton instead of a single bone: 7,345 objects in 53 zones, mostly lamps, torches and braziers of Luclin and the Planes of Power. They are now in the glTF and in the collision, in their resting pose (`MeshExportHelper.InPose`). Trees and grass on a single bone keep the collision they had; the game makes their [trunks solid](solid-trees.md) itself. Zones extracted before that need one more run of `--what zones --only ...`, and their folders in the cache have to be deleted, because the game does not notice a newer glTF.

`EmitterWriter` also writes `<zone>_emitters.json` beside the glTF: for every particle emitter its place in the units of the glTF, its pictures, and how far, fast and wide the particles fly. The game makes [flames](fire.md) of those that are fire.

### Trees taken apart

The first extractor turned and moved the parts of an object on bones without the middle of each part. Trees with more than one part stood too low or too high, and their branches beside the trunk. In the 29 zones of `Shared/RestoredZones.cs` this went for 116 models (counted once per zone) that stand there 72,546 times. In the Swamp of No Hope about 3,000 trees hung in the air because of it. The same zones also missed thousands of plants.

- **How it was proven:** a second reader, written from the file formats alone, put every model together from the bones in EverQuest's archives. Today's extractor agreed with it for all 169 models, the old files for 53. On December 29, 2026.
- **The repair:** `ZoneRestorer` runs the extractor for such a zone right before it is converted, so on the first visit, or in `server-files.cmd` and on a server that prepares its own zones. It takes 2 to 13 seconds more, once. The zone is written to a folder of its own first and then moved over the old files, and `bones.txt` beside the glTF says that it is done. If the installation that the zone came from is not there any more, the old files stay, with a warning in the log.
- **The extractor compiles `RestoredZones.cs` without the rest of `Shared`.** What needs other types belongs in `RestoredZones.Game.cs`. Nothing but `ZoneRestorer` builds the extractor, and a failed build only leaves a warning in the log, so build it after any change there: `dotnet build tools/EqExtractor -c Release`. On December 29, 2026 it was broken for some hours, which is why `objectsVersion` went to 2 while `bones.txt` says 1.
- `RestoredZones.VersionOf` is in `zone.json` as `objectsVersion`. **After a change to it raise `Wire.Protocol`**, because trunks are solid.
- `--what poses` compares the extracted zones with the bones in the archives and only reads. "WRONG" names a model that stands elsewhere.

## Movements of the player races

A human, a dwarf woman or a troll has only a few movements of its own. EverQuest plays those of another race for the rest, and its files do not say which. `Scan.Races` has the pairs, such as `hum,elm`. On 2026-12-27 all 28 player models were compared with the older set in `lantern`: every movement is the same.

Spell pictures come from `SpellEffects`, `ActorEffects` and `EnvEmitterEffects`. EverQuest keeps the DDS files there upside down, and the converter turns them.

## Held items with bones

Until 2026-12-27 the extractor left the vertices of most held items with bones where the bone has them, without the bone's own scale, turn and place. The Singing Short Sword came out 256 times too long. 47 of the 480 models were wrong. Two patches in `MeshExportHelper.cs` and `SkeletonHierarchy.cs` fix it: the bone is looked up by its full name, and the center of the mesh moves with the bone.

## Checked

- All 74 zones were extracted and converted for the game without an error.
- `CAMP_CHECK_DOORS_ONLY=models` with `--self-test` finds all 652 door models in 138 zones.
- The arrival spots of the new zones were tried with `CAMP_CHECK_ZONELINES_ONLY=<zone>`. About 20 had no floor, because the server data has x and y the wrong way round there. They are fixed, and every zone that had one was tried again without a failure. See [zone lines](../research/zone-lines/README.md#other-findings).
- Characters wear the seven armor textures of Velious from `quarm/global17` to `global23`. See [equipment looks](equipment-looks.md).
