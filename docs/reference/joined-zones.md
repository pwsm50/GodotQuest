# Joined zones

Two or more of EverQuest's zones as one, without a zone line between them. Four have replaced their old zones: **The Commonlands** (`commonlands`), made of West and East Commonlands, **The Desert of Ro** (`desertofro`), made of North Ro, the Oasis of Marr and South Ro, **The Burning Dreadlands** (`burningdread`), made of the Burning Woods and the Dreadlands, and **The Overthere Frontier** (`overthefrontier`), made of the Frontier Mountains and The Overthere.

The old zones are no places any more. Their codes, such as `commons` or `oasis`, are only the names of the files that the joined zone is made of: every zone line, ship, spell and quest leads to the joined zone, and no list names the old ones.

## How it works

Nothing of EverQuest is in the repository. `Shared/JoinedZones.cs` says which zones belong together, how far each is moved, and where they meet. The rest is made from the files and data of the old zones:

- **On the player's computer**, by the converter (`ZoneJoiner.cs`), on the first visit. It cuts the ground of both at the seam, takes each object from the zone that owns the place it stands on, removes the zone lines between them, and writes `eq-assets/joined/<zone>`: 16 MB for the Commonlands, plus 90 MB in `godot-cache`, as for any zone. Textures and object shapes stay in the old zones' files.
- **In the game**, when it reads the data (`JoinedContent.cs`): creatures, routes, events, ground items, doors, stations, quests, zone lines, loot, music, sounds and emitters of both, moved with their zone. A correction to one of the old zones counts for the joined one too.

**Coordinates.** The first zone keeps its own, so all of West Commonlands has EverQuest's numbers. East Commonlands is moved by -6700.81 along X, which is where its ground covers the same ground of West Commonlands exactly. Scripts of each zone still see their own zone's code and coordinates. `/loc` also gives the numbers of the old zone, as guides do. The bestiary has those of the joined zone.

**Numbers.** Routes, spawn conditions, zone lines and doors have numbers that both zones use. Those of later parts are raised by 100,000 each (`JoinedZone.Number`). Creature types and spawn points are unique in all of EverQuest and stay.

## On trial

A row with `Trial: true` stands beside its old zones. Nothing leads to it but debug mode's list of zones (Esc, Debug mode, F8), and the old zones stay as they are. To make it final, take `Trial` away, raise `Wire.Protocol` and follow "How the old zones went".

| Zone | Made of | Borders |
|---|---|---|
| `desertofro` The Desert of Ro (final) | North Ro, Oasis, South Ro | Y -1447; Y -5798 to -6900 in steps, because only the Oasis has the sea |
| `cabilisreach` The Cabilis Reach | Field of Bone, Warsliks Woods, Emerald Jungle, Swamp of No Hope | X 4916, X -1594, Y -4140 |
| `burningdread` The Burning Dreadlands (final) | Burning Woods, Dreadlands | Y -4484 |
| `overthefrontier` The Overthere Frontier (final) | Frontier Mountains, The Overthere | Y 6026 |
| `faydwer` The Wilds of Faydwer | Greater Faydark, Butcherblock, Lesser Faydark, Steamfont | passes at X 2620, Y -2650 and X -2161; open ground from X 3140 to 4062 at Y -2800; rock elsewhere |

- **Lands.** Each part owns one or more rectangles (`Land`). Where two overlap, the first part in the list wins. The borders (`Seams`) follow from the rectangles.
- **Blending.** Where both grounds differ, `Blend` says over how many units from the border they are raised or lowered to meet halfway. Objects, solid walls, creatures and routes go along. Water stays level.
- **Height.** `ShiftZ` raises a part. Steamfont lies 108.47 units (33 m) higher in `faydwer` than alone.
- **Rock walls.** With `Cliffs`, a wall of rock closes a border wherever the two grounds differ, and something solid and unseen stands above it. Butcherblock's southeast corner would lie on Lesser Faydark, so it ends at Y -2800. Stops of creatures' routes behind a border are left out (two goblin and orc routes), except in an opening.
- **Openings.** `Opening` names a rectangle where the mountains along a border are cut down to `OpeningHeight` and players walk straight across. The converter (`ZoneJoiner.Opening.cs`) cuts both grounds: level at the border, gentle for the first units, then a slope of 1.15 until it meets the old mountain. Beside the opening the cut follows the neighbor's ridge, so no wall is left standing. Trees sink with the ground, buildings stay whole, and `ZoneFence` takes nothing there for the end of the world. `faydwer` has one, about 900 units wide, between Butcherblock and Lesser Faydark (Y -3040 to -2440, X 3140 to 4200), with a tower in it.
- **Greater Faydark's creatures** come from a list of its own with names instead of numbers. In a joined zone they carry `NpcDef.OldZone`, and Greater Faydark has to be the first part.
- **Unseen walls.** EverQuest closes each zone with tall unseen walls, which would stand in the middle of the joined land. `ZoneFence.cs` finds the land inside each part's walls and leaves out the pieces that have such land of any part on both sides. The outer walls stay. `FENCE_MAP=<file>.pgm` draws what it found.
- **Ships, small boats and ladders** come to a joined zone once it is final (`Sailings.cs`, `Ladder.cs`), at the old places. While a zone is on trial they stay in the old ones.
- **Light and weather.** Each part keeps its own light, fog, sky, dark treetops, and kind and amount of weather (`ZoneSky.Areas.cs`). What is on screen is that of the place the camera is at, mixed over 60 m on both sides of a border. So Greater and Lesser Faydark are dimmed by day, Butcherblock and Steamfont are not. All parts throw the same dice for rain and storms, so a storm comes over all of the zone together, as a blizzard in the Dreadlands and a thunderstorm in the Burning Woods. Weather set by hand counts everywhere. Nothing is sent, as in any zone.
- **Fog over a sea.** `SeaFog` hides the backs of cliffs that no player was meant to see. In `cabilisreach` the seas of three zones are one, and from the islands at Y 3500 one would see across them. The fog is by the place of the camera, thickens over 450 units on the way from the coast, lets a quarter through at 130 m and less than a hundredth at 500 m, and covers the sky too. Each player's own game draws it.
- **Banks of fog.** `FogBanks` fill the empty gaps between two zones, where the land behind ends in the air: on both sides of the Field of Bone's sea in `cabilisreach`. They stand at a place of the world, thickest in the middle and thin at the sides, so one sees them from any distance and doesn't get into them, whatever the camera does (`ZoneSky.Banks.cs`, `banks.gdshader`). They have the color of the zone's fog at each hour. The sheet covers what is solid, and water includes `banks.gdshaderinc` and adds them by itself. Other see-through things in front stay clear, and those behind would shine through. Nothing is sent. `faydwer` and `desertofro` were tried and have none: trees hide the edges of the one, and the rocks at the end of the other's sea look whole without it. The others need none.
- **Creatures** of the Oasis whose routes cross the border walk on South Ro's ground there, up to 3.4 m higher or lower than before.
- **Trees of Kunark.** The parts are read from EverQuest again first where that is due (`ZoneRestorer`), as for a single zone.

## Rules for code

- Never compare or look up `ZoneCode` with a zone's data directly if the zone can be a joined one:
  - `JoinedZones.Like(zone)`: for what a whole zone has one of (experience, mounts).
  - `ZoneSky.Mood` and `ZoneSky.WeatherArea`: the light and weather where the camera is. `JoinedZones.AreaOf(zone, part)` names the weather of one part.
  - `JoinedZones.Holds(zone, other)`: whether a creature or place of `other` belongs here.
  - `JoinedContent.HomeOf(zone, type)`: the old zone of a creature, for loot, class, script, bestiary.
  - `JoinedZones.Now(zone)`: the zone that is there now, for a code that comes from data, a save or a player.
  - `SpellDestination.Now()` and `ZoneExits.Now(exit)`: the same for a place, moved with its zone.
  - `WorldSession.OldZoneAt(place)`: the old zone at a spot, for what depends on where one stands (music, foraging).
  - `NpcDef.IsOfFaydark(zone)`: whether a creature is from Greater Faydark's own list. Do not compare the zone's code with `gfaydark`.
- Materials of a part carry its name in front. Compare names through `JoinedZones.Bare(name, zone)`, or water, fire and map colors go unrecognized.
- Whoever moves something by a part's `ShiftX` and `ShiftY` must also add `ShiftZ`.
- New data with one file or row per zone needs a reading rule for joined zones.
- After a change to a joined zone's ground raise `JoinedZones.Version` and `Wire.Protocol`. The zone converts again by itself.

## Join another pair

1. **Are they the same land?** Most neighbors of EverQuest repeat a strip of the other's ground behind the zone line. Compare the corners of both grounds: with the right shift hundreds match to a centimeter. Good candidates lie in a row outdoors. Zones that only meet at a tunnel or a gate have no common ground and need new land, which this does not make.
2. **Choose the seam** inside the common strip, along one axis, where no building stands. Objects are never cut, a tree on the seam is taken from one side.
3. Add a row to `JoinedZones.All`, a name to `ClassicZoneContentDatabase`, and a kind in `ZoneExits` if the era is not the first part's.
4. Run the checks below. Zones turned against each other cannot be joined, only moved ones.

## Which other zones fit

All neighbors in the game were compared on 2026-12-29: once by the corners of the whole ground, once by those near each zone line. The shift is what a place of the second zone gains to lie in the first one's coordinates, in EverQuest's units (X, Y, height). None is turned.

| First, second | Shift | Meeting |
|---|---|---|
| nro, oasis | 0, -4432, 0 | about 1,300 units across the whole width. At Y -2427 99% of the ground is within 1 unit. |
| oasis, sro | 0, -3447, 0 | about 1,200 units, the ridge with its pass. The dunes differ by up to 5-20 units, so heights must be blended. |
| ecommons, nro | -3073.31, -5069.53, 0 | the whole tunnel is in both. No straight line parts the lands: the seam must go by area. |
| fieldofbone, warslikswood | 8281.28, 0, 0 | pass, 100% the same at X 4886 |
| emeraldjungle, fieldofbone | 6624.44, 0, 0 | pass, 100% at X 5010 |
| fieldofbone, swampofnohope | 0, -8950.97, 0 | pass, 100% at Y -4105 |
| burningwood, dreadlands | 0, -8454.59, 0.84 | pass, 100% at Y -4824 |
| frontiermtns, overthere | 0, 12038.88, 0 | pass, 100% at Y 4070 |
| emeraldjungle, trakanon | 31.03, -7430.16, 0 | fits, walls inside the strip |
| gfaydark, lfaydark | 86.25, -4806.94, 0 | tunnel, 100% at the best place |
| steamfont, lfaydark | 4397.37, -334.31, -108.47 | winding pass, needs a height shift |
| innothule, sro | -1.5, 5778.44, 0 | tunnel, 100% at Y 2750 |
| lavastorm, nektulos | -491.34, -5226.22, 0 | tunnel, 100% at Y -2479 |
| innothule, feerrott | 5030, 0, 0 | tunnel, 100% at X 1923 |
| qeytoqrg, qey2hh1 | -2571, 1133, 3 | tunnel, 100% at X -3386, height differs |
| lakerathe, rathemtn | -5330, -894, 6 | tunnel, 100% at X -2248, height differs |
| freporte, nro | -1044, -5474, -28 | neck of land, needs a height shift |
| ecommons, freportw | -2394, 0, -26.25 | 100%, needs a height shift |

- **Same place, but the ground differs:** northkarana-southkarana (309.22, -7402.75), firiona-swampofnohope (0, 9438.75), lakerathe-southkarana (0, 12941.94), eastwastes-greatdivide (11810.22, 0), eastwastes-iceclad (-16640, 0), burningwood-skyfire (0, 10983), frontiermtns-lakeofillomen (-7951, 0), overthere-warslikswood (-8479, 0), ecommons-nektulos (1289, 4253), feerrott-rathemtn (6514, 1), commons-kithicor (5322, -588).
- **No common ground found:** among others the rest of the Karanas, the city quarters of Qeynos and Freeport, Cabilis, Highpass and Highkeep, and Luclin.
- **Not looked at closely:** dungeons in two parts with the same coordinates (Guk, Solusek's Eye, Neriak, the Hole and Paineel).
- Zones that each fit a neighbor can lie on each other: Swamp of No Hope and Trakanon's Teeth do when both hang on Emerald Jungle and Field of Bone. Draw the whole chain before joining it.
- **Faydwer**, looked at closely on 2026-12-29. All three passes are in both neighbors' files. In Greater Faydark's coordinates: lfaydark (86.25, -4806.94, 0), butcher (5767.63, -330.1, 0), steamfont (-4311.12, -4472.63, 108.47). Butcherblock's southeast corner lies on Lesser Faydark, about X 2750 to 4050 and Y -3150 to -2800: there Butcherblock has mountains without spawn points, Lesser Faydark 11 spawn points.
- **The orc runner** is Butcherblock's alone (route 4 of its data, in `faydwer` 100004). He comes up in front of the first tree at X -2838, Y -971, or an orc pawn or centurion in his place (46, 27 and 27 in 100, every 3 minutes). He runs past the chessboard, over the hills in the north and along the road to the docks, which takes 12 minutes, then south and back west past the crossroads, where he vanishes after 21 minutes. Players remember the same way: [Allakhazam](https://everquest.allakhazam.com/db/npc.html?id=7737), [Project 1999](https://wiki.project1999.com/Orc_runner), [Runen](http://www.runen.co.uk/Everquest/Zones/Quests/NFelwithe/GeneralJyleel.htm). `CAMP_CHECK_JOINED_ONLY=runner:butcher` or `runner:faydwer` follows him all the way.

## How the old zones went

As soon as a row stands in `JoinedZones.All`, its parts are gone. Nothing else has to be switched:

- **Ways in**: zone lines, portals, travel spells, doors, lines in the client's own files, and quests that move or bind somebody. They are moved while they are read (`ZoneExits`, `ZoneRegions`, `MobClasses`, `QuestEngine`).
- **Lists**: `EqAssetsIndex.Zones`, `ZoneExits.Zones`, `ZonePopulation.Codes` and `MobCatalog` have only the joined zone. The files of the parts are in `EqAssetsIndex.Ingredients` and `ZonePopulation.Files`.
- **Saved characters** (`CharacterSave.OldZones.cs`): place, bind point, corpses, loot and quest notes move when the character is read, also on a server.
- **Saved zones**: which creatures were dead, what lay on the ground and what shops had bought is not taken over.
- **Prepared files** of the old zones in `godot-cache` are deleted at the next start of the game (120 MB for the Commons). `eq-assets` keeps the originals, because the joined zone is made from them.

## Checks

They need the real files of all parts and converted zones. The converter still takes the code of an old zone (`--zone ecommons`), only for the comparison.

- `CAMP_CHECK_JOINED_ONLY=commonlands` compares it with the old zones: every spawn point, route, event, door and ground item, loot, class, wares and scripts of every creature, the ground under all of them and on a 9 m grid, waters, zone lines, and the seam.
- `CAMP_CHECK_JOINED_ONLY=walk:<zone>` finds ways on foot between spawn points on both sides of each border. Teleporting across does not notice an unseen wall. Warsliks Woods and Emerald Jungle have no direct pass to the Swamp of No Hope, so it finds none there.
- `CAMP_CHECK_ONLINE_ONLY=joined:<zone>` with `--zone <zone>` (`--zone gfaydark` for `faydwer`): two players on a server, one on each side of each old border.
- `CAMP_CHECK_JOINED_ONLY=pictures:<zone>` takes pictures of the border, `frames:<zone>` measures frames at the same places, in the joined zone or an old one.
- `CAMP_CHECK_JOINED_ONLY=pictures:<zone>` with `CAMP_CHECK_JOINED_VIEWS=opening` (`faydwer`) or `sea` (`cabilisreach`): pictures of these places only. `fog` takes the banks of fog with and without them.
- `CAMP_CHECK_JOINED_ONLY=light:<zone>`: light, fog, treetops and weather of each part against the old zone, and how fast they change at the borders. With a display also pictures.
- The usual ones with `commonlands`: `CAMP_CHECK_PATHS`, `CAMP_CHECK_HEIGHTS`, `CAMP_CHECK_ZONEWALK_ONLY`, `CAMP_CHECK_BESTIARY_ONLY`.
