# Wind

`Wind.cs` is the one place that says how the wind blows. It follows from the clock and the weather, so everybody on a server has the same wind and nothing is sent.

- `Wind.At(zone)` runs from 0 to 1: 0.25 on a dry day, 0.4 and 0.6 in light and steady rain, 1 in heavy rain and in a [great storm](storms.md), 0.35 to 0.8 in snow, none indoors. It comes and goes with the rain itself, in about 20 seconds.
- `Wind.At(zone, minutes)` gives it for another time of the clock.
- `Wind.Way(zone)` is the direction, one for each zone.
- The [waves](waves.md) follow it with the mean of the last minute.
- `Wind.Clock` gives real seconds that are the same on all computers of a server. It begins anew every 600 seconds, so a movement has to fit into that a whole number of times.

## Trees

Trees and larger plants bend in this wind, trunks too, and their leaves flutter. Only the picture moves. [Solid trunks](solid-trees.md), walls, paths, clicks and everything the server knows stay where they are, so nothing about it is sent.

- **Which ones:** EverQuest places trees as objects. The prepared zone has them joined with everything else, so `ZoneTrees` looks them up in the extracted zone file (`<zone>.gltf`, beside the folder of its pictures) by the names of their models, `IsTree`. What it finds is kept as `trees.bin` in the prepared zone. Without either file nothing sways.
- **How far:** each corner gets two numbers, how many meters it bends and flutters in a storm. The bend grows with the square of the height, from nothing at the ground to `Bend(height)` at the top, 1.8 m at most.
- **What stays still:** a tree with a floor across its trunk, and trees that belong to the ground of the zone, such as those that hold Kelethin. Nothing that one can stand on moves.
- **Drawing:** `sway_tree.gdshader` and `sway_leaves.gdshader` move the corners on the graphics card, from the global values `wind` and `wind_time`, which `ZoneSky` sets for each picture. They copy the look of `TextureFactory.CreateMaterial`, so a change there belongs here as well. The back of a leaf is lit like its front.
- **One sheet for each leaf:** EverQuest gave most leaves a back of their own, up to 0.3 m behind the front. `TwinLeaves` drops it while the zone loads, because the shader shows both sides of the one that is left. Only a sheet that faces the other way and shows the same part of the picture counts as a back. The sheet that stays moves halfway to where its back was, because the sheets of a pine meet there, and a slit would open between them. `CAMP_CHECK_LEAVES=twice` keeps them, `=count` tells what is left.
- **Setting:** Escape, Graphics, Swaying Trees. On in all presets. The field is `WorldEffects.StillTrees`, so that on is what one gets without a choice.

Finding them takes 0.1 to 1.2 seconds of the loading screen in the forests measured (cloud, 4 cores), on another thread. The cost on a real graphics card is not measured.

## Rules for new code

- Whatever moves in the wind asks `Wind`, and takes its time from `Wind.Clock`, never from the shader's `TIME`.
- A model that is a tree but stands still needs its name in `ZoneTrees.TreeName`, and a higher `Version`.

## Check

`CAMP_CHECK_FEEL_ONLY=sway` with `--self-test --zone`: names, that every tree moves as a whole, and that none moves where people touch it. With a display also that the trees look as before without wind. `CAMP_CHECK_SWAY_CLIP=60` with `CAMP_CHECK_SWAY_WIND=1` saves frames, `CAMP_CHECK_SWAY_TIMING=1` measures the graphics card. `CAMP_CHECK_ONLINE_ONLY=wind` compares two players of a server. They need real zones with trees.
