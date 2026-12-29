# Private copies of raids

At the entrance of a raid the player chooses between the open world and a private copy. A copy belongs to whoever opened it and to the people of their raid or group. The open world stays as it is, its bosses too.

## For players

- Click the entrance. **Private** leads into a copy, the other button does what the entrance always did, or closes the window. Friends in the same raid or group click the same entrance and come to the same copy.
- A copy of a single boss's lair holds only the boss. It notices nobody before they cross a line, but whoever hurts it or aims a harmful spell at it has begun the fight.
- After a wipe the boss heals and waits. The dead come back through the entrance.
- The same entrance leads out. A copy closes when nobody has been in it for 30 minutes. Corpses left in there then lie in front of the entrance. Loot left on a boss is lost.
- Whoever was there while the boss fought waits 3 days before fighting it in a copy again. The open world has no such wait. A place with several bosses can be opened as long as one of them is free, and those that the opener waits for are missing from it. Friends may join as long as somebody lives there for whom they need not wait, or when everything is beaten.
- Raid zones ask on the way in, whether by foot, portal or spell. Their copies are complete. Nothing in them comes back after its death.
- Victories count like those outside: for flags, quests and the prismatic egg. Level limits, keys and flags for getting in are the same as well.
- Whoever logs out in a copy comes back in front of it. Nobody can bind in one.

| Raid | Entrance | The line |
|---|---|---|
| Lord Nagafen | The portcullis of his lair | Halfway over the bridge, 146 units from him |
| Lady Vox | The rock in front of her tunnel, the only one that opens | The mouth of her room, 110 units from her |
| Master Yael | The rock at the bottom of the Hole | 120 units from him, half of the way |
| Phinigel Autropos | A crystal in the water of the passage beside his chamber | His own 30 m |

| Nagafen and Vox together | The prismatic egg, for those who have beaten both. In the private Arena a click calls them, and leads out once they are beaten. The wait is always a day, for each character, and the egg of the open world does not rest | - |

Whole zones, by the way in: Plane of Fear, Plane of Hate, Plane of Sky, Veeshan's Peak, Plane of Growth, Temple of Veeshan, Sleeper's Tomb, Vex Thal, the Lair of Terris Thule, the Temple of Marr, the Planes of Fire, Air, Water and Earth, Ragrax, and the Plane of Time behind the sundials. Their places in front, for corpses and for logging in again, are where their exits lead. Hate has no exit, so it is East Freeport, as for the Plane of Sky.

## For the host of a server

`raidwait <hours>` sets the wait, `raidwait clear` ends every wait. `copies <number>` limits how many there may be at once, `copies off` takes the limit away, which is the default. `zones` lists them, and `load` shows what they cost. Copies are not saved: when the server stops, the fight starts over, but loot in the bags and waits remain.

## How it works

- A raid is a `RaidGate` in `Scripts/Game/Content/RaidGates.cs`: zone, the two places, bosses, door or crystal, the line. `Whole` keeps every creature of the zone. A new raid needs only a line there.
- A copy has a name such as `soldungb~nagafen~6b3337600007`: zone, raid, time. `WorldSession.ZoneCode` is still the zone, for everything about content, and `WorldSession.Place` is the copy, or the zone outside of one. **Whatever asks "is this the same place" uses `Place`, whatever asks "which zone is this" uses `ZoneCode`.** `ZoneCopy.CodeOf` and `ZoneCopy.KeyOf` turn a name that may be either into one of them.
- In a copy nothing comes back after its death, except what the death of something else brings. `RaidGates.ByZone` finds a whole zone, and `ComeToRaidZone` asks on the way in. Their bosses are all creatures marked as raid bosses in the zone's data. A place shared by several creatures always holds the boss.
- On a server, `GameServer.Copies.cs` decides who may enter which copy. A game asks with `CopyAsk` and hears `CopyOpen` with the name or the reason. `Enter` checks it again. Each copy is a `SharedZone` of its own. `CopyGone` tells every game that one has closed, and each moves its own corpses. The server keeps the waits in `raidwaits` and tells them with `RaidWaits`.
- In a private world `GameplaySession.Copies.cs` does the same. The copy is a saved zone in the world's folder, deleted half an hour after it was last written. The waits are in the character's file. Debug mode has no waits.
- The window is `Scripts/UI/GatePrompt.cs`, the crystal a smaller, longer `DragonEgg`.

## Checks

`CAMP_CHECK_FEEL_ONLY=copies` with `--self-test --zone soldungb` in a private world, `CAMP_CHECK_ONLINE_ONLY=copies` with `--zone gfaydark` for two players on a server. Both need the real zones with their regions files, and run through every raid whose zone is prepared (the second only the first of them). `CAMP_CHECK_COPIES=nagafen,vox` names the ones to look at. Under the check a server closes empty copies after 12 seconds (`CAMPCHECK_COPY_SECONDS`).

Whole zones and the Arena also pass with stand-ins for the zones. Bosses that need the real water or come from a script are not killed there: Plane of Water, Ragrax and Plane of Time.

Not tried: a raid of real players, the entrances with a real graphics card, and these with their real zones: all whole zones, the Arena.
