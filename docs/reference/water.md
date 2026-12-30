# Water

Code: `WaterSurface.cs` and `Shaders/water.gdshader` (surface), `UnderwaterView.cs` and `Shaders/underwater.gdshader` (view under water), `ZoneRegions.cs` (volumes), `PlayerController.cs` (swimming).

- Zone materials are matched by texture name when the zone loads, so no new bake is needed. Lava has its own surface, see below. Blood, stone and solid ground painted like a liquid keep their textures. See-through sheets of slime and green water (`OverItsOwnBed`) are water, because their beds and undersides often share the name. New zones may need a name added in `WaterSurface.Classify`. The names of Velious to Planes of Power are in, except the sludge, which has its own surface too, and the beds that share their pool's texture. The maps use the same names to draw water.
- The shader works in world space: moving ripples, refraction, colour that deepens with distance through the water, and sky reflection. The colour comes from the average of the painted texture, so each zone keeps its hue.
- Under water the fog thickens and a full-screen shader moves the picture by about 0.2% to 0.3% of its size. Interface panels are not affected.
- Swimming starts with water at 70% of body height. The controls match debug flying without the double tap: level movement, Space up, Shift down. Speed is 70% of normal, more with the Swimming skill, and air runs out (see [survival](survival.md#breath)). Shift does not slow the swimmer. Space stops with only the head above the surface, and stands up where the bottom is within reach.
- A swimmer who swims against an edge pulls themselves out, with nothing but the key for forward. Everybody reaches edges up to 1 m over the water (`OutOfWaterReach`), whatever their size, because a swimmer's feet hang up to 2 m below it. `CAMP_CHECK_FEEL_ONLY=climbout` tries it with a gnome, a human and an ogre all over the loaded zone, `CAMP_CHECK_ONLINE_ONLY=climbout` on a server.
- The body tips toward the real movement (`SwimTilt.cs`), around its middle and for looks only: collision, camera and name stay level. It runs between 83 degrees down and up. Backward and sideways tip like forward, so nothing flips. Sinking after a fall does not tip it.
- From the end of a swim until the feet touch the bottom the swimming pose stays, instead of a moment of the jump.
- Without movement `SwimIdle` plays `l09`, treading water, and `p06` is the stroke. EverQuest gave women of the human-like races and both genders of dwarves, halflings and gnomes the same clip for both. They tread with the stroke at 60% speed, leaning back 62 degrees. `SwimShape` measures this from the model, along with how far to lower a treading body so that only the head is out at the surface.
- Other players and test players (`SpawnedNpc.IsPlayer`) use the same code in `ContentWorldRenderer.Tip`. The server only sends "swims", and each game works out the direction from the movement, so the protocol is unchanged. Creatures do not tip yet: giving their actor a `SwimTilt` and `SwimShape` is enough.
- `CAMP_CHECK_FEEL_ONLY=swimpose` checks all this on the player, or on a woman of another race with `CAMP_CHECK_SWIM_AS=HighElf`. Start it with `--headless --fixed-fps 60` to judge the blends, because a busy computer makes jumps of its own. `swimraces` measures every playable model. With a display both take pictures.
- `WaterSplashes.cs` makes the splashes for the player and for mobs within 70 m. Entering water faster than 2.5 m/s makes a big one sized by speed and body. Moving through water shallower than 72% of body height makes a small one for each stride. Sounds are `waterin` and `wattrd_1/2`. Every wading step is heard, quietly and with random pitch, volume, spacing and spray so no two sound or look alike, but swimming at the surface sounds only every 2.4 s.
- A fall never carries the player more than about 3 m under, whatever the height (`PlungeSpeed`).
- Water sounds play on the `Environment` audio bus, which has its own slider in the audio settings. `GameSettings.Apply` creates the bus.

Large waters have [waves](waves.md).

## Foam at the shore

- Most water lies still and has no foam at all: swamps, ponds, rivers, canals and fountains. `WaterSurface.Swell` says how much the water of a zone moves: 1 in the `Seas`, 0.35 in the `Lakes`, else 0. A new zone with a coast or a big lake needs its name added there.
- Only the main level of such a zone moves (`WaterSurface.MainLevel`, the height at which most of its water lies), so a pond or a fountain behind the beach stays still.
- The foam comes in small torn patches that run up the beach, linger and dissolve. Noise decides where and when, so most of a shore has none at any moment. There is none at walls, trunks, posts and hulls, only where the ground is fairly level.
- `to_shore` in `water.gdshader` works out the distance to the waterline from the slope of the bed behind the surface. The older foam went by the depth along the line of sight, which made it a wide white band on flat ground and a thin line at everything else.
- Each player's own game draws it. Nothing is sent, and two players may see different patches.

## Streams

- `Streams.cs` finds them while the game joins the ground, so no zone has to be prepared again. `Shaders/stream.gdshader` draws them, in the color of the zone's own water.
- `water.gdshader` is for level water: it takes everything higher than the camera for water seen from below. On a slope that made a flat, dark sheet above eye level, and a line across the stream at the height of the eye.
- Water is a stream if it hangs together, slopes over at least 20 square meters and drops at least 1 m. Level stretches up to 32 m wide between the slopes run too. Wider ones are ponds and lakes, and stay level water.
- Each corner stores in its texture coordinates which way the water runs and how fast, up to 5 m/s. The way leads along the stream to its lowest place, as level stretches and small bumps don't tell. After a slope the water stays fast and white for a while.
- Many streams have a second sheet for their lower side, 5 cm off and cut differently. It is left out.
- Where a stream falls steeply by 1.5 m or more, it gets the foam and spray of [waterfalls](#waterfalls).
- It is only a picture, made by each player's own game. Where one swims comes from EverQuest's volumes, for server and game alike. In Firiona Vie these fit the depth: nearly all water deeper than 1.2 m has one.
- Zones with streams: Firiona Vie, Lake of Ill Omen, Warsliks Woods, Stonebrunt Mountains, Great Divide, Hollowshade Moor, Plane of Growth. In Emerald Jungle, Trakanon's Teeth and the Swamp of No Hope a few pieces of water slope as well. Only outdoor zones were searched.
- `CAMP_CHECK_FEEL_ONLY=streams` with `--self-test --zone` checks a zone and, with a display, takes pictures by day and by night. `CAMP_CHECK_ONLINE_ONLY=streams` does it on a server, and needs the real `firiona`.

## Waterfalls

- `Waterfalls.cs` prepares them while the game joins the ground, so no zone has to be prepared again. `Shaders/waterfall.gdshader` draws them: clear at the crest, torn into soft strands that stretch as they fall, see-through in between, and white where they land.
- EverQuest builds a fall of up to four sheets in one place, front and back, solid and see-through. Only one is kept. A sheet behind another, such as the far side of a thick fall, stays.
- Each corner stores in its texture coordinates how far it is below the crest and above the landing. An edge counts as the end of a fall only if no other piece goes on from there.
- Where a fall of 1.5 m or more lands it gets foam on the water and drifting spray (`Shaders/spray.gdshader`), one mesh for each cell of the zone.
- All falls that `WaterSurface.Fall` names share this look, in the color of their own painting. The streams and falls of the later Planes (`blufall01`) keep their own, which follows the painting, and those of sludge and lava have theirs.
- The see-through sewage in Chardok (`charpoop1`), into which its waterfalls fall, is drawn as water. Before, its upper and lower side were both drawn as solid pictures in one place and flickered. The solid pieces of the same name keep their painting.
- It is only a picture, made by each player's own game. Nothing is sent.
- `CAMP_CHECK_FEEL_ONLY=falls` with `--self-test --zone` checks a zone and, with a display, takes pictures (`CAMP_CHECK_VIEWS=near,upper` picks views in `chardok`). `CAMP_CHECK_FALLS_CLIP=60` with `--fixed-fps 15` also saves that many frames. `CAMP_CHECK_ONLINE_ONLY=falls` checks falls and [banners](texture-looks.md#sheets-back-to-back) on a server, and needs the real `chardok`.

## Beds

- EverQuest painted the floor and sides of many pools with the picture of the water itself: solid water (`d_w1`) under see-through water (`t50_w1`). Drawn as water, such a floor showed the emptiness behind it, and ankle-deep pools looked like holes.
- `PoolBeds.cs` gives all solid water under a see-through sheet, down to 7 m, a bed of stone while the zone loads: the zone's own rock under water (`watrock1`), or else the painting it has. Floors that go on from there below the surface belong to it. Solid water without a sheet over it stays water, and so does a pool under the floor of another.
- That stone was painted green, and the water tints it again by its depth. `Plain` takes most of the painted color out, so shallow water is clear and deep water still green.
- Seen in the Hole. The files of Neriak's third gate, Paineel and the Temple of Cazic-Thule have such beds too. Not every zone was searched.

## Zones and gaps

- The volumes come from `<zone>_regions.json`, in whichever folder the zone was extracted to (`EqAssetsIndex.RegionsFile`). Until 2026-12-27 only `world` was searched, so the 74 zones from the second installation had no water, lava or zone lines.
- Icy water (`freezingwater`: Sleeper's Tomb and part of the Acrylia Caverns) swims like any other.
- EverQuest painted some pools without marking a volume, for example all the water of the Halls of Honor and much of the Dawnshroud Peaks. Some seas also run on past the last volume, as in Cobalt Scar and Timorous Deep. `WaterGaps.json` fills those from the surface down to the floor. `node tools/build-water-gaps.cjs` finds them in every extracted zone. Run it again after extracting a zone, and add a new liquid's texture name to its list.
- The Tower of Solusek Ro is left out, as its lava without a volume hangs over rooms and filling it would flood them.
- `CAMP_CHECK_FEEL_ONLY=liquid` with `--self-test --zone` drops the player into the liquid of any zone at several places, and takes pictures with a display. `CAMP_CHECK_LIQUIDS` asks all zones at once, see the tool.

## Slime

- The slime of Upper Guk, Lower Guk, Runnyeye and Cazic-Thule is marked `waterblocklos` in the region files, EverQuest's water that blocks the line of sight. It swims like water at the same speed. The view inside is green and fades within a few metres, and splashes are green. In Upper Guk it is a layer of 0.6 m on top of ordinary water, and Lower Guk has one patch about 3 m wide.
- Its see-through sheets (`slime1`) are drawn by `water.gdshader` with `scum`: hardly any sight into it, and patches of algae that drift slowly, gather at walls and are lit like the ground. The slime falls of Runnyeye are [waterfalls](#waterfalls). The maps keep drawing it as slime.
- It does no damage. No source says that it did in EverQuest, and none says outright that it did not.
- Creatures keep their line of sight through it, unlike in EverQuest.
- `CAMP_CHECK_FEEL_ONLY=slime` with `--self-test --zone` checks a zone.

## The orb of Cazic-Thule

- `CrystalOrb.cs` takes the painted ball (`grnwtr1`, but not the level pools of that name) out of the zone while the ground is joined, and puts a round one in its place, 15.2 by 13.2 m, drawn by `Shaders/crystal_orb.gdshader`. The view bends where it enters and runs through the ball to whoever swims in it, or out at the far side, whose soft facets break it up.
- Its light breathes slowly. The spikes around it throw shadows by the player's setting for lights (`LightShadows.Carry` with `bodies: false`), but whoever swims in it does not, or a big creature would darken the room.
- It is only a picture, made by each player's own game, and nothing is sent. The water one swims in, the walls and the creatures are unchanged. EverQuest marks it as slime, but `UnderwaterView.InOrb` keeps the view inside clear.
- `WaterGaps.json` has water in a few meters between the orb and the bowl under it, which EverQuest does not have. Without it the orb could be entered from above only.
- `CAMP_CHECK_FEEL_ONLY=temple` checks the slime and the orb and, with a display, takes pictures (`CAMP_CHECK_VIEWS=slime,slimelow,orb,orbnear,orbroom,inside`). `CAMP_CHECK_TEMPLE_CLIP=48` with `--fixed-fps 15` saves that many frames of each. `CAMP_CHECK_ONLINE_ONLY=temple` does the same on a server with a second player.

## Sludge

- The sewage of the later planes is one painted liquid, `a12_01` for pools and `cd_falls01` for falls: green in the Plane of Disease, brown in the Crypt of Decay and the Planes of Innovation, Torment, Tranquility and Time. `SludgeSurface.cs` replaces it with `Shaders/sludge.gdshader` and holds the two sets of colours. The maps draw it as slime.
- It is only a look. The volumes stay what EverQuest marked: water in the Plane of Disease and the Plane of Time, lava in the Crypt of Decay, where it burns as before. In the Planes of Innovation, Torment and Tranquility the sludge has no volume of its own. `ZoneRegions.IsSludge` knows which volumes have it on top; in the Plane of Time that is two pools, listed in `Filthy`.
- `UnderwaterView.SludgeSight` sets how far one sees in it. Muck runs off the view for 2.2 s after coming up.
- `SludgeLife.cs` has the big bubbles within 24 m, the shreds under the surface, and the filth on the player (`Shaders/sludge_coat.gdshader`, drawn once more over body and gear). It stays for 12 s and falls off over 75 s, or 5 s in clean water. Waders are dirty only as far up as they stood in it. Other players and creatures stay clean.
- A screen mostly full of sludge costs about 1.8 ms on Paul's graphics card at 3440 x 1440.
- `CAMP_CHECK_FEEL_ONLY=sludge` with `--self-test --zone` checks a zone and, with a display, takes pictures.

## Lava

- The zone files mark lava in the same region tree as water (`lava` in `<zone>_regions.json`), so no new bake is needed. `ZoneRegions.Contains` and `Carries` are true in both, `IsLava` only in lava, and `Burns` also in the walls of fire below. Everything that works in water, such as mobs swimming after the player, works in lava.
- Zones that have it: Lavastorm Mountains, Solusek's Eye, Nagafen's Lair, the Temple of Solusek Ro, Grobb, the Plane of Fear and North Freeport, and from later eras Skyfire Mountains and Veeshan's Peak. Of the later zones, eleven do: the Acrylia Caverns, Shadeweaver's Thicket, Vex Thal, the Temple of Veeshan, Dragon Necropolis, the Bastion of Thunder, the Crypt of Decay, the Plane of Fire, the Plane of Tactics, the Tower of Solusek Ro and the Plane of Time.
- In the Plane of Fear the lava volume is the ring of fire, and in North Freeport a thin glowing pane. Both burn but are not liquid (`OnlyFire` in `ZoneRegions.cs`).
- One swims in the ring of fire in the Plane of Fear, as in EverQuest, at the speed of lava and up to its top 46 m high. `ZoneRegions.Carries` answers where one swims, `Contains` only where there is liquid. So the fire has no splashes, no murky view and no drowning. Creatures that hunt someone swim up after them, in a private world and on a server, or the fire would be a safe place. Patrols walk through it on the ground. Leaving it high up ends in a fall. `CAMP_CHECK_ONLINE_ONLY=fire` checks it with two players on a server, and `CAMP_CHECK_ONLINE_ONLY=copies` with `CAMP_CHECK_COPIES=fear` in a private copy. Both need the real zone.
- Swimming is 50% of normal speed instead of 70%, and wading with lava above a quarter of body height 75%. Under the surface one sees the character plainly at the usual camera distance and walls within some 15 m, through fog and faint swirls. `UnderwaterView.LavaSight` sets how far. On the character select screen only a light orange tint is left, see [character select](character-select.md). Splashes glow, and the water sounds play at 62% pitch, because EverQuest has none for lava.
- Lava burns the player at once and then every 2 seconds: 50, less one point for every 3 points of fire resistance, never below 10 (`CombatEngine.Lava.cs`). A character with no fire gear has 25 resistance and takes 42. Veeshan's Peak starts from 200. Levitating over it, invulnerability and debug flying are safe. A burn can interrupt a spell.
- Creatures, pets and test players are never hurt by lava.
- `LavaSurface.cs` replaces the painted texture with `Shaders/molten.gdshader`: plates of dark crust drifting over a glowing melt, in world space, running down on falls and steep sides. Materials are matched by name in `LavaSurface.Classify`, which covers all zones through Planes of Power. Cooled lava, such as most walls and ceilings in the Tower of Solusek Ro, stays rock. The maps use the same names to draw lava. The glow does not depend on the hour or the zone light. Grobb's pools are painted as blood and keep that. A screen full of lava costs about 2 ms on Paul's graphics card at 3440 x 1440.

Where the damage comes from:

- The most and the least, 50 and 10, are the defaults in the [EQEmu zone table](https://github.com/EQEmu/Server/blob/master/common/repositories/base/base_zone_repository.h), and its packet notes say the live game sent the same.
- The step of 3 is worked out from what players reported: [21 a hit at 88 fire resistance](https://everquest.allakhazam.com/wiki/EQ_Mob:Eejag) in Lavastorm, and in a [Project 1999 thread](https://www.project1999.com/forums/archive/index.php/t-170126.html), read only through search summaries, the least at 120 to 125, and 184 at 50 and 154 at 140 in Veeshan's Peak. The rule fits all of them.
- The 2 seconds are an estimate from the same Lavastorm report, 2,000 damage at 21 a hit in a little over 3 minutes. Another player wrote once a second. Nothing from March 2000 was found.

`CAMP_CHECK_FEEL_ONLY=lava` with `--self-test --zone` checks a zone and, with a display, takes pictures.
