# Ships and ferries

The 18 ships of EverQuest through Planes of Power sail their own routes on a timetable. You walk aboard, ride on deck and leave, also from one zone into the next.

## How to use them

- **Board** at a pier: walk up the gangplank, click the ship, or press U, the key for doors. The key and the click reach 60 m, so they also work where a small boat stops off the shore.
- **On deck** you can walk, jump, talk and fight. The ship carries you along and the view turns with it.
- **Cross a zone** by staying aboard. At the end of the leg the next zone loads and you stand in the same place on deck. The loading takes a moment, because the ship gets the next zone's files ready while it sails.
- **Leave** by the gangplank, with U while the ship lies at a pier, or over the side.
- `/boats` lists the ships of the zone, when they come and where they go.
- Where two ships meet at sea, U or a click takes you from one to the other.
- Log out aboard and you come back on deck if the ship is in that zone, or else on its pier.

## The ships

| Ships | Route | Opens with |
| --- | --- | --- |
| Siren's Bane, Stormbreaker | East Freeport, Ocean of Tears, Butcherblock, and back | Classic |
| Sea King, Golden Maiden | South Qeynos, Erud's Crossing, off Erudin, and back | Classic |
| Sabrina | Erudin's pier to the ship offshore | Classic |
| The Gwenavyne | The ferry in Halas | Classic |
| Barrel Barge, Muckskimmer | Oasis of Marr, Timorous Deep | Kunark |
| Bloated Belly | Timorous Deep, the Overthere | Kunark |
| Shuttle I to IV | Butcherblock, Timorous Deep, to the Maiden's Voyage | Kunark |
| Maiden's Voyage | Timorous Deep, Firiona Vie | Kunark |
| Island Shuttle | The elven docks in Timorous Deep to the Maiden's Voyage | Kunark |
| Gondola | The canals of West Cabilis | Kunark |
| Pirate Runners' Skiff | North Ro, Iceclad Ocean | Velious |
| Icebreaker | Between the shores of the Iceclad Ocean | Velious |

A ship appears only while its [expansion](expansions.md) is open. A round trip takes 9 to 24 minutes.

## Online

- Where a ship is follows from Norrath's clock alone, which the server hands to every game. Nothing is sent for the ships themselves, and everybody sees them in the same place.
- Each player's game owns its own place on deck. It sends the ship and the place on it, so others see you stand still on a moving deck.
- Players on one ship arrive in the next zone within a few seconds of each other, each as soon as their own game has loaded it.

## Where the game differs

- The routes and stops are EverQuest's, from the TAKP data of 2026-11-18. The waits at the piers are adjusted so that ships that meet do meet.
- Gangplanks are new. EverQuest's decks lie 1.4 m below the piers, and people jumped.
- Icebreaker's western stop and some landing points on the shore are chosen by hand, at the nearest dry ground.
- You are not harmed by a hull. It lets a swimmer in its way through.
- The small boats that players row themselves are missing. So are the crews and the pirates on deck.
- Creatures do not follow you onto a ship.
- A computer without a ship's model shows a plain raft of the same size.

## Code and checks

- `tools/build-boats.cjs` writes `Scripts/Game/Content/Boats.json` from the TAKP dump. Stops and piers are in tables at its top. Change the script, not its output.
- `Sailings` turns the clock into a place, `Ferries` holds the ships of a zone, their hulls and gangplanks, and `GameplaySession.Boats.cs` does the riding.
- A ship that turns up in a zone already carries whoever stood on it (`Aboard` in `SpellDestination` and in the save).
- `CAMP_CHECK_BOATS=rules` with `--self-test` checks the timetables. A list of zones, such as `CAMP_CHECK_BOATS=freporte,oot`, boards, rides and leaves every ship there. `CAMP_CHECK_BOATS="voyage:Stormbreaker"` rides one ship through all its zones. `CAMP_CHECK_BOATS_WALK=1` limits a zone run to the gangplanks and the key.
