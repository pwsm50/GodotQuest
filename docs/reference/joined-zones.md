# Joined zones

Two or more of EverQuest's zones as one, without a zone line between them. The first is **The Commonlands** (`commonlands`), made of West and East Commonlands.

**This is a trial.** Enable debug mode in the Escape menu and choose The Commonlands under the zones of the debug window. On a server that takes the debug tools. `commons` and `ecommons` stay as they are, and every zone line, spell and quest from elsewhere still leads to them.

## How it works

Nothing of EverQuest is in the repository. `Shared/JoinedZones.cs` says which zones belong together, how far each is moved, and where they meet. The rest is made from the files and data of the old zones:

- **On the player's computer**, by the converter (`ZoneJoiner.cs`), on the first visit. It cuts the ground of both at the seam, takes each object from the zone that owns the place it stands on, removes the zone lines between them, and writes `eq-assets/joined/<zone>`: 16 MB for the Commonlands, plus 90 MB in `godot-cache`, as for any zone. Textures and object shapes stay in the old zones' files.
- **In the game**, when it reads the data (`JoinedContent.cs`): creatures, routes, events, ground items, doors, stations, quests, zone lines, loot, music, sounds and emitters of both, moved with their zone. A correction to one of the old zones counts for the joined one too.

**Coordinates.** The first zone keeps its own, so all of West Commonlands has EverQuest's numbers. East Commonlands is moved by -6700.81 along X, which is where its ground covers the same ground of West Commonlands exactly. Scripts of each zone still see their own zone's code and coordinates. `/loc` and the bestiary give the numbers of the old zone, as guides do.

**Numbers.** Routes, spawn conditions, zone lines and doors have numbers that both zones use. Those of later parts are raised by 100,000 each (`JoinedZone.Number`). Creature types and spawn points are unique in all of EverQuest and stay.

## Rules for code

- Never compare or look up `ZoneCode` with a zone's data directly if the zone can be a joined one:
  - `JoinedZones.Like(zone)`: for what a whole zone has one of (sky, weather, experience).
  - `JoinedZones.Holds(zone, other)`: whether a creature or place of `other` belongs here.
  - `JoinedContent.HomeOf(zone, type)`: the old zone of a creature, for loot, class, script, bestiary.
  - `WorldSession.OldZoneAt(place)`: the old zone at a spot, for what depends on where one stands (music, foraging).
- New data with one file or row per zone needs a reading rule for joined zones.
- After a change to a joined zone's ground raise `JoinedZones.Version` and `Wire.Protocol`. The zone converts again by itself.

## Join another pair

1. **Are they the same land?** Most neighbors of EverQuest repeat a strip of the other's ground behind the zone line. Compare the corners of both grounds: with the right shift hundreds match to a centimeter. Good candidates lie in a row outdoors. Zones that only meet at a tunnel or a gate have no common ground and need new land, which this does not make.
2. **Choose the seam** inside the common strip, along one axis, where no building stands. Objects are never cut, a tree on the seam is taken from one side.
3. Add a row to `JoinedZones.All`, a name to `ClassicZoneContentDatabase`, and a kind in `ZoneExits` if the era is not the first part's.
4. Run the checks below. Zones turned against each other cannot be joined, only moved ones.

## What a final switch needs

So far nothing outside knows the joined zone. To replace the old ones, everything that names `commons` or `ecommons` has to end in `commonlands`, the East's with its shift. One function that turns an old zone and place into the new one, used at these points, does it:

| What | Where | Without it |
| --- | --- | --- |
| Zone lines in: Befallen, Kithicor, West Freeport, Nektulos, North Ro | `ZoneExits.Of`, `From` | One arrives in the old zone |
| Travel spells (Ring and Circle of Commons, Common Gate and Portal, translocations), safe spots | `ZoneExits.Spells`, `Safe` | The same |
| Quests of other zones that move somebody there or signal its creatures | `QuestEngine.Eq`, `Destination` | The same, or nobody hears it |
| Characters saved there | `CharacterSave`: zone, position (world meters, so East moves by -2042.4 along Z) | They wake in the old zone or in the air |
| Bind points, corpses, dropped items, waypoints | The same save, and `ServerStore` on a server | Lost or in the old zone |
| Saved zones: who is dead until when, quest marks, shops, forced weather | `WorldSave`, `SharedZone` | Everything is back up once, traders forget what they bought |
| Bestiary | `MobCatalog` | Lists the old zones, which is harmless and matches guides |
| Lists of zones: debug window, GM commands, tracking of friends, loading ahead | `EqAssetsIndex.Load`, `ZoneNames` | Old zones can still be chosen |

Old saves have to be moved once and keep a mark that it is done. The server moves its own at the start, after a backup. The switch and its reverse should ship as one version, since a player and a server that disagree would stand in different zones.

## Checks

They need the real files of all parts and converted zones.

- `CAMP_CHECK_JOINED_ONLY=commonlands` compares it with the old zones: every spawn point, route, event, door and ground item, loot, class, wares and scripts of every creature, the ground under all of them and on a 9 m grid, waters, zone lines, and the seam.
- `CAMP_CHECK_ONLINE_ONLY=joined`: two players on a server, one on each side of the old border.
- `CAMP_CHECK_JOINED_ONLY=pictures:<zone>` takes pictures of the border, `frames:<zone>` measures frames at the same places, in the joined zone or an old one.
- The usual ones with `commonlands`: `CAMP_CHECK_PATHS`, `CAMP_CHECK_HEIGHTS`, `CAMP_CHECK_ZONEWALK_ONLY`, `CAMP_CHECK_BESTIARY_ONLY`.
