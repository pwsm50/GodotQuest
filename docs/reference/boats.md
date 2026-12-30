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

## Small boats to steer yourself

30 small boats lie in seven classic zones: Ocean of Tears 13, Lake Rathetear 7, The Desert of Ro (the old Oasis) 3, Qeynos Hills, Toxxulia Forest and Dagnor's Cauldron 2 each, Erud's Crossing 1.

- **Get in** with a click or U, from up to 10 m away.
- **Take control** with a right-click on the boat or U, once you are in it. The movement keys then steer it, also autorun and both mouse buttons. The same again lets go. **Get out** by jumping over the side.
- It goes 3.5 m a second, a bit more than half your running speed. Spirit of Wolf and everything else that makes you run faster makes it faster too. Backwards it goes at half speed.
- Others can ride along. Only one player steers, and nobody can take the boat from them.
- It stays where you leave it. After ten minutes with nobody in it, it is back at its place.
- Shores, piers and hulls stop it. A zone line takes you to the next zone, but not the boat. If you log out in it, you are in the water when you come back.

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
- Small boats are different. The game of whoever steers one says where it is, ten times a second. The server decides who that is, keeps every boat's place, tells the others and sends empty boats back. Both use `RowBook`. In a private world, and in a zone that the server cannot share, the game keeps its own.
- Each player's game owns its own place on deck. It sends the ship and the place on it, so others see you stand still on a moving deck.
- Players on one ship arrive in the next zone within a few seconds of each other, each as soon as their own game has loaded it.

## Where the game differs

- The routes and stops are EverQuest's, from the TAKP data of 2026-11-18. The waits at the piers are adjusted so that ships that meet do meet.
- The Barrel Barge, the Muckskimmer and the Pirate Runners' Skiff lie 4.9 to 6 m lower than the database says, where their hulls hung in the air. Their model is a platform on two pontoons, and the platform is the deck. It now floats 0.8 m over the water, level with the dock in the Oasis, and the pontoons are under water (`RAFT` in `tools/build-boats.cjs`). At that dock they stand partly in the lake bed. Sabrina and The Gwenavyne have the same model but keep their height, because the pier at Erudin and the banks in Halas are as high as their platform.
- The Bloated Belly lies 1.4 m lower in Timorous Deep, as deep in the water as the ships at Butcherblock.
- Gangplanks are new. EverQuest's decks lie 1.4 m below the piers, and people jumped.
- Icebreaker's western stop and some landing points on the shore are chosen by hand, at the nearest dry ground.
- You are not harmed by a hull. It lets a swimmer in its way through.
- The ships have no crews and no pirates. No source shows any on deck, so they stay empty (Paul, 2026-12-28).
- The places, the model and the walking speed of the small boats are EverQuest's (TAKP data), and so is taking control with a right-click ([eqlwiki](https://eqlwiki.com/A_Boat)). How fast they turn, the reach, the U key, the ten minutes and that the floor stays dry are chosen here. Each lies up to 4 m from its place in the data, where it floats free of the shore.
- Creatures do not follow you onto a ship.
- A computer without a ship's model shows a plain raft of the same size.

## Code and checks

- `tools/build-boats.cjs` writes `Scripts/Game/Content/Boats.json` and `RowBoats.json` from the TAKP dump. Stops and piers are in tables at its top. Change the script, not its output.
- Gangplanks only lead to dry ground, never to the ground under water.
- `Sailings` turns the clock into a place, `Ferries` holds the ships of a zone, their hulls and gangplanks, and `GameplaySession.Boats.cs` does the riding. `Ferries.Small.cs`, `GameplaySession.SmallBoats.cs` and `RowBook.cs` are for the small boats.
- The Maiden's Voyage and the Icebreaker have animations (`Clips` in `Ferries`): `p01` at rest, `l02` repeats under way, and `l01` plays once between them. `l01` opens the sails of the Maiden's Voyage, but lifts the paddle wheel of the Icebreaker out of the water, so there it plays backwards when the ship leaves. Each game works this out from the ship's place, so nothing is sent for it.
- The floor of a small boat lies 2 cm over the water. `BoatLid` lays an invisible sheet across the inside of the hull, which marks the picture (stencil value 1), and `water.gdshader` draws nothing there. It lies at 2.5 of the model's units, close under the rim, so that waves outside stay below it. It hides any water below the sheet, whatever its height, and moves with the boat. Ships have decks high over the water and need none.
- On [waves](waves.md) boats are only drawn bobbing and tilting (`Ferries.Afloat`). A ship at a pier lies still, so that its gangplank fits. Their place, hull and deck stay on the calm water.
- A ship that turns up in a zone already carries whoever stood on it (`Aboard` in `SpellDestination` and in the save).
- `CAMP_CHECK_BOATS=rules` with `--self-test` checks the timetables. A list of zones, such as `CAMP_CHECK_BOATS=freporte,oot`, boards, rides and leaves every ship there, and steers every small boat. `CAMP_CHECK_ONLINE_ONLY=rowing` has two players share one. `CAMP_CHECK_BOATS="voyage:Stormbreaker"` rides one ship through all its zones. `CAMP_CHECK_BOATS_WALK=1` limits a zone run to the gangplanks and the key.
