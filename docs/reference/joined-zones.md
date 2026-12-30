# Joined zones

Two or more of EverQuest's zones as one, without a zone line between them. The first is **The Commonlands** (`commonlands`), made of West and East Commonlands.

The old two are no places any more. `commons` and `ecommons` are only the names of the files that the joined zone is made of: every zone line, spell and quest leads to `commonlands`, and no list names the old ones.

## How it works

Nothing of EverQuest is in the repository. `Shared/JoinedZones.cs` says which zones belong together, how far each is moved, and where they meet. The rest is made from the files and data of the old zones:

- **On the player's computer**, by the converter (`ZoneJoiner.cs`), on the first visit. It cuts the ground of both at the seam, takes each object from the zone that owns the place it stands on, removes the zone lines between them, and writes `eq-assets/joined/<zone>`: 16 MB for the Commonlands, plus 90 MB in `godot-cache`, as for any zone. Textures and object shapes stay in the old zones' files.
- **In the game**, when it reads the data (`JoinedContent.cs`): creatures, routes, events, ground items, doors, stations, quests, zone lines, loot, music, sounds and emitters of both, moved with their zone. A correction to one of the old zones counts for the joined one too.

**Coordinates.** The first zone keeps its own, so all of West Commonlands has EverQuest's numbers. East Commonlands is moved by -6700.81 along X, which is where its ground covers the same ground of West Commonlands exactly. Scripts of each zone still see their own zone's code and coordinates. `/loc` also gives the numbers of the old zone, as guides do. The bestiary has those of the joined zone.

**Numbers.** Routes, spawn conditions, zone lines and doors have numbers that both zones use. Those of later parts are raised by 100,000 each (`JoinedZone.Number`). Creature types and spawn points are unique in all of EverQuest and stay.

## Rules for code

- Never compare or look up `ZoneCode` with a zone's data directly if the zone can be a joined one:
  - `JoinedZones.Like(zone)`: for what a whole zone has one of (sky, weather, experience).
  - `JoinedZones.Holds(zone, other)`: whether a creature or place of `other` belongs here.
  - `JoinedContent.HomeOf(zone, type)`: the old zone of a creature, for loot, class, script, bestiary.
  - `JoinedZones.Now(zone)`: the zone that is there now, for a code that comes from data, a save or a player.
  - `SpellDestination.Now()` and `ZoneExits.Now(exit)`: the same for a place, moved with its zone.
  - `WorldSession.OldZoneAt(place)`: the old zone at a spot, for what depends on where one stands (music, foraging).
- New data with one file or row per zone needs a reading rule for joined zones.
- After a change to a joined zone's ground raise `JoinedZones.Version` and `Wire.Protocol`. The zone converts again by itself.

## Join another pair

1. **Are they the same land?** Most neighbors of EverQuest repeat a strip of the other's ground behind the zone line. Compare the corners of both grounds: with the right shift hundreds match to a centimeter. Good candidates lie in a row outdoors. Zones that only meet at a tunnel or a gate have no common ground and need new land, which this does not make.
2. **Choose the seam** inside the common strip, along one axis, where no building stands. Objects are never cut, a tree on the seam is taken from one side.
3. Add a row to `JoinedZones.All`, a name to `ClassicZoneContentDatabase`, and a kind in `ZoneExits` if the era is not the first part's.
4. Run the checks below. Zones turned against each other cannot be joined, only moved ones.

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
- `CAMP_CHECK_ONLINE_ONLY=joined`: two players on a server, one on each side of the old border.
- `CAMP_CHECK_JOINED_ONLY=pictures:<zone>` takes pictures of the border, `frames:<zone>` measures frames at the same places, in the joined zone or an old one.
- The usual ones with `commonlands`: `CAMP_CHECK_PATHS`, `CAMP_CHECK_HEIGHTS`, `CAMP_CHECK_ZONEWALK_ONLY`, `CAMP_CHECK_BESTIARY_ONLY`.
