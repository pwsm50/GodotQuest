# Solid trees

Trunks and thick roots stop players and creatures. Leaves, bushes, grass and thin stems do not.

**Why they were open.** Trees from Kunark on hang on a bone, so that they can sway. The extractor leaves such objects out of the zone's collision (`Collision.cs`), because grass and leaves would come with them. 21 of 42 zones looked at had open trees: Burning Woods, City of Mist, Dreadlands, Eastern and Western Wastes, Emerald Jungle, Field of Bone, Firiona Vie, Frontier Mountains, Great Divide, Plane of Growth, Iceclad Ocean, Lake of Ill Omen, Overthere, Skyfire, Stonebrunt, Swamp of No Hope, Timorous Deep, Trakanon's Teeth, Wakening Land and Warsliks Wood. In Greater and Lesser Faydark, Kithicor, Nektulos and the Feerrott they were solid all along.

## How it works

`ZoneTrunks.cs` compares the extracted zone file (`<zone>.gltf`) with the collision when the zone loads, and adds what is missing. No zone has to be extracted or prepared again.

- **Which objects:** trees by the names of their models (the same list as [swaying trees](wind.md#trees), without bushes, grass and ferns), and a short list of others that EverQuest left open: tiki totems, posts, light poles, the monuments of the Wastes, some fences and gravestones, crates and barrels.
- **Which parts:** only surfaces without holes in their picture, so no leaves. Nothing that begins more than 15 m above the foot.
- **Left as they are:** a model of which EverQuest made at least 5 % solid. Trunks thinner than 0.25 m a meter above the foot.
- **Still open on purpose:** chairs, torches, lamps, flags, tents, plants and mushroom caps.
- **Kept:** in `trunks.bin` in the prepared zone. The search takes 0.1 to 1 second the first time, reading it later 5 to 260 ms (cloud, 4 cores).

Walls for spells, Tab, creatures' ways and cameras all come from the same collision, so trunks count for them as well. On open ground 65 % (Emerald Jungle) to 96 % (Timorous Deep) of places 30 m apart still see each other. In Kithicor, whose trees were always solid, it is 66 %.

Whoever was saved inside a trunk, arrives in one or spawns in one is put beside it (`WorldSession.OutOfTrunk`). Creatures on a route of EverQuest walk around trunks like around walls, see [pathfinding](pathfinding.md).

## Online

The server and every player need the same trunks. Each finds them in its own files. A server without the extracted files needs `trunks.bin`, which `server-files.cmd` gathers. **A server that got its files before December 29, 2026 needs `server-files.cmd` once more**, otherwise its creatures walk through trunks and players do not.

After a change to what counts as solid raise `ZoneTrunks.Version`, and `Wire.Protocol` with it.

## Trees in the air

EverQuest itself placed some trees in the air, a few of them hundreds of meters up. Paul (December 29, 2026): "they can be removed, it's fine." The converter leaves them out of outdoor zones, from the picture and from the walls (`HangingTrees.cs`). A tree counts if there is more than 2 m of air under its lowest root, also 2 m around its foot. Trees on slopes, with a root over an edge, or outside of the zone's ground stay. So do those of the Plane of Air and the Plane of Mischief.

About 80 trees in 21 zones went that way, most of them in the Warsliks Woods (31) and the Greater Faydark (14). The 14 zones among them that needed no new reading (`RestoredZones.Cleared`) are prepared again on the next visit.

`zone.json` lists what was left out as `leftOut`, together with the [objects placed twice](eq-extractor.md#objects-placed-twice). **Code that reads the zone's glTF again has to skip these**, as `ZoneTrunks` does.

Most of the trees that once hung in the Swamp of No Hope were a mistake of ours, see [trees taken apart](eq-extractor.md#trees-taken-apart).

## Checks

- The converter's `--hanging` names the trees that hang in the air in every zone, and changes nothing.
- `CAMP_CHECK_TRUNKS=<zone>,<zone>` with `--self-test`: rays against trunks, creatures inside them, how far one sees. `CAMP_CHECK_TRUNKS_LIST=1` names the trunks that a ray misses.
- `CAMP_CHECK_FEEL_ONLY=trunks --zone burningdread` runs a player into eight trunks. `CAMP_CHECK_ONLINE_ONLY=trunks` does it on a server with a second player.

They need real zone files. The other 110 or so zones were not looked at one by one; the same rule applies there.
