# Zone lines and other ways into another zone

Every way out of a zone uses EverQuest's own places. The full tables, up to and including Planes of Power, are in [the research](../research/zone-lines/README.md).

## Zone lines

- The volumes come from the zone files in the local EverQuest install, the same ones the original client used. Walk, fall or swim into one and you leave.
- Each volume either names its destination or has a number that `ZoneLines.json` looks up.
- A line can keep one of your coordinates. Along a wide border you arrive at the point where you crossed.
- You face the way EverQuest says, or keep facing the way you were going.
- The front of your body counts too, so a jump against a portal on a high sill is enough. The one to the Plane of Fear stands on such a sill.
- After arriving, lines do nothing until you have stood clear of all of them. This keeps you from being sent straight back.
- Some lines stay in the same zone, such as the teleporters in Erudin, Felwithe and Paineel.
- The first visit to a zone prepares it, which takes a moment. You can keep moving meanwhile.
- Falling out of the Plane of Sky leads to East Freeport.

## Boats

A ship lies at each pier. Click it from within 25 m of the boarding spot to sail.

| From | To |
| --- | --- |
| East Freeport | Ocean of Tears, west side |
| Ocean of Tears, west side | Butcherblock Mountains |
| Butcherblock Mountains | Ocean of Tears, east side |
| Ocean of Tears, east side | East Freeport |
| South Qeynos | Erud's Crossing |
| Erud's Crossing | Erudin |
| Erudin | South Qeynos |
| Oasis of Marr | Timorous Deep, north (Kunark), and back |
| Timorous Deep, north | The Overthere, and back |
| Butcherblock Mountains, south pier | Timorous Deep, southwest (Kunark), and back |
| Timorous Deep, southwest | Firiona Vie, and back |
| North Ro | Iceclad Ocean, the pirates' island (Velious), and back |
| Iceclad Ocean, west | Iceclad Ocean, east, and back |

## Travel spells

Clerics, druids, shamans, necromancers, wizards, magicians and enchanters have Gate, which leads home. Druids have their rings and circles, wizards their gates and portals, and both have the spells that evacuate to another zone. Wizards reach the Planes of Hate and Sky with Alter Plane at level 46. Levels, mana, cast times and landing spots come from the spell data. Spells up to level 20 are learned automatically and later ones are sold as scrolls, like all others.

The Plane of Fear is entered through its portal in the Feerrott, which is a zone line.

## Later expansions

Their ways stay closed until the host [opens them](expansions.md). Someone already in a later zone, through debug travel, can move around within its era.

## Where the game differs

- Boats do not sail. In EverQuest they travelled between the piers on a schedule and you stood on deck. A click replaces the trip.
- At Erudin the ship waited offshore and a small boat went between. Here the ship lies at the pier.
- Alter Plane does not use up its component.
- Spells that take a group take the real players in it. Test players stay behind.
- Eleven volumes have no known destination and do nothing. They are listed in the research.
- The road between East Freeport and North Ro is shifted sideways by 1,047 units, because the two zones do not line up in the newer client's files.

## Code and checks

- `tools/build-zone-lines.cjs` writes `ZoneLines.json` and the research tables. Change the script, not its output.
- `ZoneRegions` finds the volume at a point, `ZoneExits` holds the data, `GameplaySession.Travel.cs` does the crossing and arriving, and `Ferries` draws the boats. Anything else that moves the player to another place calls `GameplaySession.Travel`.
- `CAMP_CHECK_ZONEWALK_ONLY=<zone>` with `--self-test` walks the player into every line of that zone, with real movement and collision, from where travellers from the other side arrive. It names what stands in the way. `CAMP_CHECK_ZONEWALK_VERBOSE=1` shows each step. Add `--headless --fixed-fps 60` to run it faster than real time.
- `CAMP_CHECK_ZONELINES_ONLY` with `--self-test`: `1` checks the rules, a zone code crosses every line of that zone, clicks every teleporter to another zone and lands at every way into it, and `travel` really goes from Greater Faydark to Butcherblock.
