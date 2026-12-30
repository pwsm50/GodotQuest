# Zone lines and other ways into another zone

Every way out of a zone uses EverQuest's own places. The full tables, up to and including Planes of Power, are in [the research](../research/zone-lines/README.md).

## Zone lines

- The volumes come from the zone files in the local EverQuest install, the same ones the original client used. Walk, fall or swim into one and you leave.
- Each volume either names its destination or has a number that `ZoneLines.json` looks up.
- A line can keep one of your coordinates. Along a wide border you arrive at the point where you crossed.
- You face the way EverQuest says, or keep facing the way you were going.
- **Circles** one waits in for ten seconds, such as the spires to the Nexus and the platforms back, show violet specks of light that rise from their edge, brighter the longer you wait (`PortalCircles.cs`). They are there only while the way is open. Each player's game draws its own, and nothing is sent. `CAMP_CHECK_PASSAGES=faydwer` checks them.
- The front of your body counts too, so a jump against a portal on a high sill is enough. The one to the Plane of Fear has [ramps](fear-portal.md), so nobody has to jump there.
- After arriving, lines do nothing until you have stood clear of all of them. This keeps you from being sent straight back.
- Some lines stay in the same zone, such as the teleporters in Erudin, Felwithe and Paineel.
- From 30 to 100 m before a line, depending on how fast you are, the next zone loads out of sight, see [below](#loading-ahead). Whoever crosses once it is there sees no loading screen.
- Otherwise the loading screen comes the moment you touch a line. On the first visit to a zone it also covers preparing that zone, with one bar for both.
- Falling out of the Plane of Sky leads to East Freeport.

## Loading ahead

`CampCheckApp.Ahead.cs` looks four times a second for the closest way into another zone (`GameplaySession.WayNear`): zone lines, doors and stones to click, the spires once you have waited in them for 2 seconds, and the ship you are on during its last 45 seconds in this zone.

1. **Within ten seconds of running**, 56 m without spells, but at least 30 m and at most 100 m (`AheadMeters`), the zone loads as behind a [wormhole](wormhole.md), in a 3D world of its own: first its surroundings, then all of it, then creatures and windows (`WorldSession.FillAheadAsync`). None of the last two is in the scene yet. In between, `DrawAheadAsync` draws the zone in a picture of 64 pixels that nobody sees, a bit further each time, so that the graphics card is ready for the crossing. After an update the card needs up to three seconds for the very first such picture, so the first loading screen draws an empty one (`EffectShaders.DrawSmallAsync`). A zone nobody has visited is converted first, at low priority.
2. **Crossing** (`StepOverAsync`) saves, swaps the two zones and puts the windows and the creatures within 40 m into the scene in one long frame. Creatures further away follow in the next frames, 2 ms in each (`ContentWorldRenderer.Follow`). The new zone goes on with the old one's sky in its own colors (`ZoneSky.Follow`), because the first picture of a new sky takes long. Quest scripts begin in the third frame (`Settled`), the old zone is taken apart from the seventh, and the memory clean-up waits 0.6 s (`ShortPauses.Hold`). The screen shows the last picture of the old zone until then. Autorun goes on. Closed windows wait: they follow in the next second, about 60 nodes in each frame, and all at once when a key or button is pressed (`GameplaySession.AddWindow`). If something is still missing, it loads behind the loading screen, without sparing the frames.
3. **Going away** drops the zone after ten seconds beyond one and a half times that distance, or at once beyond three times. There is never more than one. Between two lines, the other zone takes over when its line is 6 m closer.

Whoever has just arrived stands beside the way back. That zone loads only once they come 2 m closer to the line again.

Everything about the character, such as wounds, gear and quests, is taken at the crossing. Windows and creatures come from files: when a window is moved, a setting changes or the zone's saved world is written, the zone is loaded again (`StampOf`). [Settings](settings.md) are one object that all zones share, so only their count of changes is in there. **A new file that windows or creatures read while they are made belongs in there.** A window that is made ahead must not take the place of the one on screen before it enters the scene. **Listen to anything that outlives the zone in `_EnterTree`, never in a constructor**, because a zone that is dropped was never in the scene. **Make a new window in `MakeOverlays` and put it into the scene with `AddWindow`**, so that the crossing stays short. Whatever listens to the server stops in `WentOffline`, because the old zone's windows are freed a few at a time.

`CAMP_CHECK_ZONELINES_ONLY=pace:<zone>` measures frames, memory and the crossing. After each part it prints what every frame of more than 40 ms was busy with (`Pace.Lap`, `Pace.Watch`). Printing itself takes 2 to 3 ms a line on Windows, so it waits until the measuring is over.

Not loaded ahead: whole raid zones, where the game asks first which copy you want, private copies, zones that are closed to the character, and the way home after a death.

On a server nothing changes until the crossing. The server hears of it as with a wormhole, and refuses it in the same way.

## Behind the loading screen

`CampCheckApp.ZoneChange.cs` does this for what was not loaded ahead: zone lines, ships, clicked doors, deaths and private copies, and for teleports to a zone nobody has visited. Other teleports use a [wormhole](wormhole.md).

1. The screen appears, and the player and the old zone stand still.
2. The character is saved. Online, the game then tells the server that the player is on the way (`Msg.Underway`). They stay online and in their group, but have left the zone: others no longer see them, and creatures let go.
3. The old zone goes, the next one is prepared if need be, and loads.
4. If it cannot be prepared or loaded, or the server does not let the player in, they come back to the last firm ground they stood on, and the chat says why.

## Boats

Ships sail between the zones on a timetable, with their passengers on deck. See [ships and ferries](boats.md).

## Travel spells

Clerics, druids, shamans, necromancers, wizards, magicians and enchanters have Gate, which leads home. Druids have their rings and circles, wizards their gates and portals, and both have the spells that evacuate to another zone. Wizards reach the Planes of Hate and Sky with Alter Plane at level 46. Levels, mana, cast times and landing spots come from the spell data. Spells up to level 20 are learned automatically and later ones are sold as scrolls, like all others.

## The old planes

| Plane | Way in for everybody |
| --- | --- |
| Hate | the flame on the top floor of the spectres' tower in the Oasis of Marr, at (411, -379, 131). Walking into it is enough. |
| Sky | the [wind around the lone rock](sky-updraft.md) in the bay of East Freeport, at (-1212, -418) |
| Fear | its portal in the Feerrott, which is a zone line |
| Growth | its portal in the Wakening Land |

- All four ask for level 46, by every way in: on foot, by spell, with somebody else's spell, into a private copy, and for test players. Debug Mode passes. EverQuest limited [Fear](../research/raid-mobs/fear.md) to 46 on 10 August 1999, and [Growth](https://eqlwiki.com/Plane_of_Growth) asked for the same. `PlaneAccess.TooLow` holds the levels.
- A character below 46 who wakes up in one of them is brought out: beside the entrance for Hate and Sky, otherwise where the way out leads.
- The flame and the wind end where the wizards' Alter Plane does, and ask whether it shall be the open world or a [private copy](raid-copies.md).
- The other raid zones of Velious and Luclin have no level, because no reliable source was found. The Planes of Power [have their own](planar-flags.md).

## Later expansions

Their ways stay closed until the host [opens them](expansions.md). Someone already in a later zone, through debug travel, can move around within its era.

## Where the game differs

- Alter Plane does not use up its component.
- The flame and the wind did not lead anywhere in EverQuest. Only wizards could bring people to Hate and Sky.
- Spells that take a group take the real players in it. Test players stay behind.
- Eleven volumes have no known destination and do nothing. They are listed in the research.
- The road between East Freeport and North Ro is shifted sideways by 1,047 units, because the two zones do not line up in the newer client's files.

## Code and checks

- `tools/build-zone-lines.cjs` writes `ZoneLines.json` and the research tables. Change the script, not its output.
- `ZoneRegions` finds the volume at a point, `ZoneExits` holds the data, `GameplaySession.Travel.cs` does the crossing and arriving. Anything else that moves the player to another place calls `GameplaySession.Travel`.
- `CAMP_CHECK_ZONEWALK_ONLY=<zone>` with `--self-test` walks the player into every line of that zone, with real movement and collision, from where travellers from the other side arrive. It names what stands in the way. `CAMP_CHECK_ZONEWALK_VERBOSE=1` shows each step. Add `--headless --fixed-fps 60` to run it faster than real time.
- `CAMP_CHECK_ZONELINES_ONLY` with `--self-test`: `1` checks the rules, a zone code crosses every line of that zone, clicks every teleporter to another zone and lands at every way into it, `travel` really goes from Greater Faydark to Butcherblock, and `first` checks the loading screen, a first visit and the way back. `CAMP_CHECK_ONLINE_ONLY=zoning` does the same on a server. These two delete the prepared Butcherblock, so give them a `--cache` of their own.
- `CAMP_CHECK_ZONELINES_ONLY=ahead` and `CAMP_CHECK_ONLINE_ONLY=ahead` check loading ahead, crossing, turning back and what is left in memory. `CAMP_CHECK_BOATS=ahead:Stormbreaker` sails a whole round that way.
- `CAMP_CHECK_ZONELINES_ONLY=pace:butcher`, with a window and `--zone gfaydark`, measures frames, memory and the crossing at each stage of loading ahead. `pace:memory,butcher,7,ahead` goes back and forth seven times, to see whether memory grows (`usual` for the loading screen, `drop` to turn back each time).
