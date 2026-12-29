# Private copies of raids

At the entrance of a raid the player chooses between the open world and a private copy. A copy belongs to whoever opened it and to the people of their raid or group. The open world stays as it is, its bosses too.

## For players

- Click the entrance. **Private** leads into a copy, the other button does what the entrance always did, or closes the window. Friends in the same raid or group click the same entrance and come to the same copy.
- A copy of a single boss's lair holds only the boss. It notices nobody before they cross a line, but whoever hurts it or aims a harmful spell at it has begun the fight.
- After a wipe the boss heals and waits. The dead come back through the entrance.
- The same entrance leads out. A whole raid zone and the private Arena have a crystal for that beside the place where players arrive, only the Plane of Sky has none: falling off its islands leads to East Freeport, as in the open world. A copy closes when nobody has been in it for 30 minutes. Corpses left in there then lie in front of the entrance. Loot left on a boss is lost.
- The moment a boss falls, everybody who was there while it fought is locked out of fighting it in a copy for 3 days. The lockout ends 2 hours early, after 2 days and 22 hours, so that a raid may begin at the same hour every time. The open world has no lockouts.
- **Lockouts** at the top of the character sheet, the key **I** or `/lockouts` open a window with every lockout, the time left, and the day and time when it ends, on this computer's clock. The first to end comes first. Bosses who follow one another in one fight share a line. The chat names the day and time as well when a boss falls. A place with several bosses can be opened as long as one of them is free, and those that the opener waits for are missing from it. Friends may join as long as somebody lives there for whom they need not wait, or when everything is beaten.
- Raid zones ask on the way in, whether by foot, portal or spell. Their copies are complete. Nothing in them comes back after its death.
- Victories count like those outside: for flags, quests and the prismatic egg. Level limits, keys and flags for getting in are the same as well.
- Whoever logs out in a copy comes back in front of it. Nobody can bind in one.

| Raid | Entrance | The line |
|---|---|---|
| Lord Nagafen | The portcullis of his lair | Halfway over the bridge, 146 units from him |
| Lady Vox | The dark rock at the top of the ramp, among the icy terrors (door 34). Door 28 is another such rock far from her | The mouth of her room, 110 units from her |
| Master Yael | The rock at the bottom of the Hole | 120 units from him, half of the way |
| Phinigel Autropos | A crystal in the water of the passage beside his chamber | His own 30 m |
| Nagafen and Vox together | The prismatic egg, for those who have beaten both. In the private Arena a click calls them, and leads out once they are beaten. The egg of the open world does not rest then. Players who have not beaten both are hunted in there, see [Nagafen and Vox in the air](dragon-flight.md) | - |

All later bosses have a crystal. Each stands on ground that players can walk to, with room around it, and out of sight of the creatures there as far as the place allows. Later testing may still move them or turn doors into entrances.

| Zone | Bosses | Remarks |
|---|---|---|
| Old Sebilis | Trakanon | Before his lair. He notices nobody farther away than 150 units |
| Karnor's Castle | Venril Sathir | |
| Chardok | Overking Bathezid | On the gallery above his court |
| Trakanon's Teeth | Emperor Ganak | |
| Dreadlands, Emerald Jungle, Skyfire | Gorenaire, Severilous, Talendor | At least 850 units from the whole route of the dragon, which notices players from 600. In the copy from 150 |
| Timorous Deep | Faydedar | In the water, 500 units from his route |
| Kael | The Statue, the Idol and the Avatar of War | One fight in three stages. The last two come outside, in the city |
| Kael | Derakor, King Tormax | Derakor has his two temple guards with him |
| Icewell Keep, Skyshrine, Velketor's Labyrinth, Dragon Necropolis | The Dain, Yelinak, Velketor, Zlandicar | |
| Cobalt Scar, Western Wastes, Wakening Land, Iceclad | Kelorek`Dar, Klandicar, Sontalak, Wuoshi, Lodizal | Clear of their routes |
| Sanctus Seru | Lord Inquisitor Seru, the four Praesertums | |
| Ssraeshza Temple | The Emperor | The Blood comes first, then he does after some minutes |
| Ssraeshza Temple | High Priest, Xerkizh, the Arch Lich | The Arch Lich is the third of three: Rhag`Zhezum, Rhag`Mozdezh, Arch Lich Rhag`Zadune |
| Akheva Ruins | Shei Vinitras, the Insanity Crawler, the Itraer Vius, the Va`Dyn | Shei comes in two stages |
| Grieg's End, the Deep, Umbral Plains | Grieg, the Overfiend, the Burrower, Zelnithak | The Burrower comes after waves of half an hour |
| Plane of Disease | Grummus | |
| Plane of Innovation | The Manaetic Behemoth | It wakes after ten of the clockwork devices |
| Plane of Valor | Aerin`Dar | Whoever opens the copy carries the Crystalline Globe |
| Plane of Justice | The Seventh Hammer | Whoever opens it carries the Mark of Justice |
| Crypt of Decay | Bertoxxulous | He stands ready in the copy, without the long event before him |
| Plane of Torment | Saryrn with Sorrowsong, the Keeper of Sorrows | |
| Bastion of Thunder | Evynd, Emmerik and Agnarr in his tower | Whoever opens it carries the Symbol of Torden |
| Tower of Solusek Ro | Solusek Ro, Jiva, Arlyxir, Rizlona, Xuzl, the Protector of Dresolik | The crystal for Solusek Ro stands behind the door that asks for his flags |
| Drunder | Tallon Zek, Vallon Zek, Rallos Zek | The copy for Rallos holds the whole zone, because his fight needs it |

Left out are raid creatures who are not raids of their own: Ulump Pujluk, the Seer, Jaled Dar's shade, King Raja Kerrath, the Tribunal, the commanders in Ssraeshza Temple, the giants on the ground of the Bastion, and the lesser named of the Planes of Storms, Nightmare and Decay.

Whole zones, by the way in: Plane of Fear, Plane of Hate, Plane of Sky, Veeshan's Peak, Plane of Growth, Temple of Veeshan, Sleeper's Tomb, Vex Thal, the Lair of Terris Thule, the Temple of Marr, the Planes of Fire, Air, Water and Earth, Ragrax, and the Plane of Time behind the sundials. Their places in front, for corpses and for logging in again, are where their exits lead. Hate has no exit, so it is the foot of the tower in Oasis, and for Sky it is the shore across from the [wind](sky-updraft.md) in East Freeport.

## For the host of a server

`raidwait <hours>` sets the lockout, `raidwait clear` ends every lockout. Lockouts of a day or more end 2 hours early, so 168 hours are 6 days and 22 hours. Shorter ones last as long as they say. `copies <number>` limits how many there may be at once, `copies off` takes the limit away, which is the default. `zones` lists them, and `load` shows what they cost. Copies are not saved: when the server stops, the fight starts over, but loot in the bags and waits remain.

## How it works

- A raid is a `RaidGate` in `Scripts/Game/Content/RaidGates.cs`: zone, the two places, bosses, door or crystal, the line. `Whole` keeps every creature of the zone. `Keep` names those who take part in the fight, `Later` the bosses whom a script brings, `Item` what the way in asks for. A new raid needs only a line there. `Lair` makes one with a crystal, and its places are where creatures stand or walk in the zone's data, so there is ground.
- Bosses who come one after the other are one fight: whoever waits for one of them cannot open it. In a private world the scripts start anew when the player comes back, so `ResumeFight` brings the boss who is next.
- A copy has a name such as `soldungb~nagafen~6b3337600007`: zone, raid, time. `WorldSession.ZoneCode` is still the zone, for everything about content, and `WorldSession.Place` is the copy, or the zone outside of one. **Whatever asks "is this the same place" uses `Place`, whatever asks "which zone is this" uses `ZoneCode`.** `ZoneCopy.CodeOf` and `ZoneCopy.KeyOf` turn a name that may be either into one of them.
- In a copy nothing comes back after its death, except what the death of something else brings. `RaidGates.ByZone` finds a whole zone, and `ComeToRaidZone` asks on the way in. Their bosses are all creatures marked as raid bosses in the zone's data. A place shared by several creatures always holds the boss.
- On a server, `GameServer.Copies.cs` decides who may enter which copy. A game asks with `CopyAsk` and hears `CopyOpen` with the name or the reason. `Enter` checks it again. Each copy is a `SharedZone` of its own. `CopyGone` tells every game that one has closed, and each moves its own corpses. The server keeps the lockouts in `raidwaits` and tells them with `RaidWaits`, together with its own time, so that a wrong clock on a player's computer does not change how long one lasts. `RaidCopies.Lockouts` makes the list for `Scripts/UI/LockoutWindow.cs`.
- In a private world `GameplaySession.Copies.cs` does the same. The copy is a saved zone in the world's folder, deleted half an hour after it was last written. The waits are in the character's file. Debug mode has no waits.
- The window is `Scripts/UI/GatePrompt.cs`, the crystal a smaller, longer `DragonEgg`.

## Checks

`CAMP_CHECK_FEEL_ONLY=copies` with `--self-test --zone soldungb` in a private world, `CAMP_CHECK_ONLINE_ONLY=copies` with `--zone gfaydark` for two players on a server. Both need the real zones with their regions files, and run through every raid whose zone is prepared (the second only the first of them). `CAMP_CHECK_COPIES=nagafen,vox` names the ones to look at. Under the check a server closes empty copies after 12 seconds (`CAMPCHECK_COPY_SECONDS`).

Whole zones and the Arena pass on their real ground, played alone. Bosses that need the real water or come from a script are not killed there: Plane of Water, Ragrax and Plane of Time.

The later lairs pass on the real ground of their zones, without its doors and other objects. With two players on a server only the Avatar of War was run, all three stages of it. The places of the crystals were measured in the zones' files: floor, walls, ceiling, water, a way on foot to creatures nearby, and who can see them. Nobody has looked at them on screen.

The crystal and the window were looked at with software rendering, posed in Permafrost.

Cost on the server, measured with nobody inside: 23 MB for a copy of Vox's lair with its real ground, 30 MB and 0.3% of one core for a Plane of Fear with 160 creatures on stand-in ground. The server itself takes about 540 MB. Raids that fight inside were not measured.

Not tried: a raid of real players, the entrances with a real graphics card, and the bosses of the Planes of Water and Time and of Ragrax.
