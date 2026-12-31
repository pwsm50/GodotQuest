# CampCheck changelog

## Unreleased — Memory after teleports

- Teleports through a wormhole no longer leave every zone you came from in memory. Until now the game grew with each port until you restarted it.

## Unreleased — No Drop items won with DKP

- No Drop items that you win with DKP arrive in your bags. Until now the points were taken and the item was lost.

## Unreleased — Lights in the dark

- The login, the first page and the loading screen stand before a dark mist in which motes of light rise. EverQuest's login painting is gone, and the game no longer copies it from an installation.

## Unreleased — New versions

- If your game is too old for a server, the list of servers says **Update needed** and what to do. The new setup file installs over the old game, and your characters stay.
- Logging out and in again in a zone that you had reached by a port or zone line no longer ends in "The game could not be started".
- Settings that only a newer version knows are kept when an older one runs in between.
- For hosts: the page **Releases** of the control panel makes the players' setup file and updates the server to the same version, as soon as nobody plays. See [releases](docs/reference/releases.md).

## Unreleased — Leaving, answering and news of friends

- Whoever quits the game or closes its window leaves the group and raid at once, as with camping. Only a lost connection keeps the place for 4 minutes.
- **R** begins an answer to whoever sent you the last tell, also after a change of zone. Factions are on **Alt+R** now. Keys that you have changed yourself stay as they are.
- That somebody comes online or goes offline shows only for friends. A lost connection, and that somebody is back, also shows for your group and raid.

## Unreleased — The game is called CampCheck

- The name in the game, the window, the setup file, its shortcuts and the control panel is **CampCheck**. EverQuest is only named where the real game is meant. Characters, settings and an installed copy stay where they are.

## Unreleased — A title screen like EverQuest's

- The login and the list of servers are in windows that always look like the theme Clean Slate. **Back** is at the top, the anti-cheat measures are a link at the bottom. The sword on the violet disc is gone, from the Escape menu too.
- Below the name it says that this is a fan-made remake. Red lines at the bottom say that Daybreak Games neither made nor endorses it, and that no money or offers are accepted.
- The windows before the world are smaller, character select too.
- **This Computer** and **Another Server** are only there for development, with `play.cmd -Private`. The game that players install has neither.

## Unreleased — Wolves on the ground

- Black wolves, young coyotes and other small wolves stand on the ground. They hung a hand's breadth above it in every zone.

## Unreleased — Exact numbers in spell descriptions

- Spells, songs and buffs say exactly what they do now, at your level and with the instrument in your hand, instead of a range such as "+5 to 17 strength". The numbers are no longer listed twice for songs.

## Unreleased — One body for every death

- Whoever dies leaves one body on the ground. Before, the corpse fell a second time beside the player who already lay there, most visibly after being knocked out. Other players see one as well.
- Auto-attack stays on or off through a knockout, as you had it.

## Unreleased — Room for more zones on a server

- A server fits about three to four times as many zones into the same memory, and a private copy of a zone that is already awake shares its ground with it.
- Zones wake several times faster. The server remembers the routes of patrols instead of working them out each time.
- An empty zone goes to sleep after two minutes instead of five. The dead still come back on time.

## Unreleased — One account for all servers

- The game begins with the login. Then comes one list of servers, **Play**, and the characters of that server. **This Computer** leads to the private world without a login.
- **Remember Me** fills in the login the next time. The password itself is never saved.
- **World Settings** is only there in the private world, and on a server for accounts that the host has given that right (`worldsettings <account> on`). They can change expansions and recovery from the game.
- A server can be hidden: only chosen accounts see it and get in.
- Accounts and characters from before stay.
- Servers that somebody hosts at home keep their own accounts and are under **Another Server**. The private world needs no login.
- For hosts: a [login server](docs/reference/login-server.md) with backups of its own, which can move to another machine with all accounts.

## Unreleased — Servers by name

- The login page offers servers by name, with how many play there. No address is shown or typed. **Another Server** still takes an address.
- A server's name in the list is what its host calls it, in the control panel or with `servername`.
- Servers that are reached by a name such as `my-name.duckdns.org` answer again. Only numbers worked before.

## Unreleased — A server that holds against attacks

- A gate now stands in front of every server. It ignores whatever does not begin like the game, keeps strangers apart from players, and drops what is too much.
- Wrong passwords are counted for each account too, so logging in to an account of one's own no longer clears guesses at another. Very common passwords are refused.
- One player can no longer slow a server or fill its memory with floods of messages or oversized characters.
- `block` closes a server to an internet address, and `load` shows what the gate turns away. See [attacks on a server](docs/reference/server-attacks.md).

## Unreleased — A control panel for the server

- `panel.cmd` opens a window that runs the hosted server without Claude: start, restart, close, update, messages, players, accounts, world settings, petitions, cheat reports, backups and every command. See [the control panel](docs/reference/control-panel.md).
- The world, or one character alone, can go back to any hour of the last two days or any of the last 30 days.
- The server counts its players every five minutes. The panel shows that as charts from a day to a year.
- The host sets how long creatures take to come back, from 5 to 1000 percent of the usual time, with a [rate of its own for named creatures](docs/reference/respawn-times.md). Raid bosses keep their times. In the panel, in World Settings or with `respawn normal 50`. Private worlds have it too.
- The host sets how much experience kills and quests give, from 10 to 10000 percent: in the panel, in World Settings or with `experience 200`. Private worlds have the setting too.
- The settings for health and mana recovery are called regeneration everywhere.
- The panel has a page Rights, which gives and takes game master ranks, debug tools and world settings.
- The panel hides a server from the list and chooses which accounts see it. Its page Accounts knows the shared accounts: new passwords and bans count for all servers.
- The panel updates itself with one button, apart from updates of the game server.
- One panel runs several servers: choose one at the top, make a new one, or remove one for good with a last backup. It says what each way to stop a server still costs.
- The panel says when the server needs a bigger machine, judged by the memory and processor it really used in the last seven days.
- Two new commands of the host: `greeting` for a text that everybody reads who comes online, and `servername`.

## Unreleased — Faster ports to crowded zones

- A teleport spell now loads the creatures and windows of the destination from the start of the cast, not only the zone. Books and stones did so already when you came close.
- Creatures load beside the zone instead of after it, and several at a time. This helps most where many different people stand, as in the Plane of Knowledge.
- Zones with many banners, books and fences are read faster. On a computer with 8 cores, a later port into the Plane of Knowledge takes about 8 instead of 15.5 seconds with nothing loaded ahead.

## Unreleased — Portals one can see

- Violet lights rise in the circles of the wizard spires that lead to the Nexus, and in those that lead back, brighter the longer you wait. They show only while the way is open.
- Running through such a circle no longer begins to load the Nexus. That starts after two seconds in it.

## Unreleased — Clear air in the Faydarks

- Greater and Lesser Faydark have no thick or dark fog any more. The sky and its light are dimmed instead: by half at midday, less in the morning and evening, not at all at night.

## Unreleased — The Burning Dreadlands and The Overthere Frontier

- The Frontier Mountains and The Overthere are one zone, The Overthere Frontier. Travel spells, quests, zone lines and the portal in the Plane of Knowledge lead there.
- Burning Woods and the Dreadlands are one zone, The Burning Dreadlands. Travel spells, quests, zone lines, the spires and Gorenaire's private hunting ground lead there. See [joined zones](docs/reference/joined-zones.md).
- The meteorite smolders in the joined zone too. On trial it was only the painted dome.

## Unreleased — DKP and bidding for loot

- Guilds on a server keep points for raiding: awards by zone, boss or time, items with winner and price, adjustments, decay and attendance, in a DKP tab of the guild window. Points can be hidden from members.
- With the raid's loot set to DKP, items go up for bids in the loot window. When time is up, whoever keeps the points confirms who gets each item. See [DKP](docs/reference/dkp.md).
- Each zone's bosses can count or not, with an amount of their own. The points go out by themselves after a kill, or the award window opens. Whoever died or lost the connection gets them too.
- Guilds and DKP also work in a private world. `/testguild` gives you a guild of 23 test players, and `/summonraid` brings them, with you as raid leader.

## Unreleased — Large zones run faster

- Creatures far away or out of view no longer cost what their skeletons did: 3 ms less for each frame in The Wilds of Faydwer and 5 ms less in The Cabilis Reach.
- Zones with much water, such as The Cabilis Reach, run faster: the light in houses made the game go through every piece of water in every frame.
- Zones load faster from the second time on: the shapes of creatures, needed for clicks, come from a file instead of back from the graphics card.
- Creatures far from everybody cost less thought in every frame.
- Leaves of trees have one layer instead of two. EverQuest gave each a back of its own, which the game doesn't need, since it shows leaves from both sides.
- What stands behind hills, trees and walls is left out again, in large outdoor zones too: The Wilds of Faydwer draws about half as much when one stands still. The search for it is faster too, so that it also works while one moves: about 1.5 ms less for each frame in The Burning Dreadlands. See [leaving out what is behind walls](docs/reference/wall-culling.md).
- One sees equally far in all directions. At the sides of a wide picture, things used to be drawn up to twice as far away as in the middle.
- Drawing can have a thread of its own, which makes large zones much faster. Off for now, as the game froze with it while it loaded a zone. `play.cmd -DrawThread` starts the game with it.

## Unreleased — The Desert of Ro

- North Ro, the Oasis of Marr and South Ro are one zone, The Desert of Ro. Ships, travel spells, quests and zone lines lead there. See [joined zones](docs/reference/joined-zones.md).
- No unseen walls are left at the old zone lines of any joined zone, and their waters are the game's own.
- Slopes far away in large zones no longer have dark triangles. The test for "under a roof" was too coarse there.
- Trees in Kunark and Velious stand on the ground again: the program that repairs them could not be built since the joined zones came. Affected zones are prepared once more on the next visit.

## Unreleased — The Sleeper awakens

- When the last of the four warders dies, omens come over everybody's screen for half an hour, one every five minutes, wherever they are. Then the Sleeper always wakes. The sphere breaks, Kerafyrm kills his way out of the tomb and goes on to Skyshrine, which stays empty for a day. In the open world this happens once, and the warders never come back.
- A private copy of the tomb starts with everybody asleep each time. There it takes six minutes, with an omen every minute for those inside.
- Kerafyrm is a raid fight for 24 players in the best gear, with attacks that must be answered in the right way. More players don't make it easier, and every death heals him.
- He drops the Breastplate of the Sleeper. Only one can ever be looted in a world, and it can be traded. See [the Sleeper's Tomb](docs/reference/sleepers-tomb.md).

## Unreleased — The Breastplate of the Sleeper

- A black breastplate with cracks of light in every color, one for each server. Used from the bags or while worn, it turns its owner prismatic for 20 minutes: a film of color over the whole body, sunshine through ice crystals in the air, footprints of frost, and Kerafyrm's shadow in place of their own. Everybody nearby sees it.
- It is the first Mythical item. Those say so in purple under their name, have a sparkling border, and tell who first looted them, on what day and at what time.
- Only players who took part in the kill can loot a Mythical item, also those who died in the fight. Whoever lost the connection asks a game master. See [the rules](docs/reference/mythical-items.md).
- It can be traded and sold to other players. No merchant takes it. See [its page](docs/reference/sleepers-breastplate.md).

## Unreleased — More joined zones to try out

- The Cabilis Reach (Field of Bone, Warsliks Woods, Emerald Jungle, Swamp of No Hope) and The Wilds of Faydwer (Greater Faydark, Butcherblock, Lesser Faydark, Steamfont) can be walked through without zone lines.
- In The Wilds of Faydwer the wall between Butcherblock and Lesser Faydark is gone. About 270 meters of open ground lead straight across, past the tower.
- The orc runner is in Butcherblock only. He starts by the first tree at the Greater Faydark line and runs to the docks and back west. The extra one in Greater Faydark is gone.
- Heavy fog lies over the sea of The Cabilis Reach, so that the backs of far cliffs can't be seen from the islands. Thicker banks stand right before the cut-off edges of the Emerald Jungle and Warsliks Woods.
- They are on trial: only debug mode's list of zones leads to them, and the old zones stay as they are. No ships sail to them yet.
- Each old zone in a joined one keeps its own light, fog, sky and weather, which change softly at the border. Only Greater and Lesser Faydark are dark in The Wilds of Faydwer. See [joined zones](docs/reference/joined-zones.md).

## Unreleased — Light falls on the right side

- Sun, torches and spells lit the wrong side of characters, creatures and everything they hold. Light and shade now follow their shape. The first time each creature appears after this change it loads a little longer, because its saved model is made anew.

## Unreleased — EverQuest's raid bosses are gear checks again

- Raid bosses can be stunned, slept, feared, charmed or rooted only where EverQuest allowed it, with its resists and level limits. The general rules from before, no stuns and at most 8 seconds of any control on players, are gone: the bosses' own spells last as long as in EverQuest.
- All of them have new health and damage, measured with 24 test players, or 12 for the smaller ones. A raid in ordinary gear that knows the fight wins about 9 of 10, a new raid about half. Poor gear nearly always loses, the best gear nearly always wins. The [tables](docs/reference/raid-tuning.md) have every number.
- Eleven more creatures count as raid bosses, among them the second form of Rizlona. Wuoshi is for 24 players now instead of 12.
- Test players in a raid prepare for a boss: they cast the resistance spells that fit its attacks, a bard sings one, and mobs can now also be controlled with the spells of lower levels.

## Unreleased — Keyring

- Keys have a keyring of their own and take no place in the bags. Whatever opens a door, a zone or a teleporter goes there by itself, from loot, quests, trades and the ground. Keys that a character has now move there from the bags and the bank.
- The key at the lower right of the character sheet opens it. A key can be picked up from there to give, trade, drop or destroy it.
- The dead keep their keyring. See [the keyring](docs/reference/keyring.md).
- The buttons of the character sheet stand in a footer as wide as the window.

## Unreleased — The Keeper of Souls comes sooner

- The first creature killed on the Keeper of Souls' island in the Plane of Sky now brings him exactly 20 minutes later. Before, a tamer had to die, and he took 48 to 80 minutes. The time also passes while nobody is there.
- In a private copy he and Bazzt Zzzt no longer leave when nobody fights them.
- Leaving the plane no longer lets you call the Keeper again before the 4 hours are over.

## Unreleased — Later guards are guards

- Thirteen guards who come to older zones with Kunark, Velious or Luclin were treated as ordinary creatures. They now behave like all others: they protect their post, bards' area songs pass over them while they are at peace, and the bestiary lists them as guards. They are six guards in the Commonlands, three in the Qeynos Hills, Shilster in North Karana, Gregor in West Karana, Trooper Vaurk in the Lake of Ill Omen and Clockwork VIIX in Ak'Anon. See [guards](docs/reference/guards.md#guards-who-came-later).

## Unreleased — The magic of the Sleeper's Tomb

- The orb on the altar in the Eastern Wastes is round and deep, with something breathing inside. Runes and bands glow on the stone, power climbs the ribs, and its cold light falls on the ice.
- The sphere around the Sleeper is a smooth shell of runes. It weakens with each dead warder and breaks when the Sleeper wakes.
- The Sleeper no longer has holes in his body and wings, and his scales shimmer. Aerin`Dar had the same holes and is whole too.
- The crystals over the four warders shine in each dragon's color, and go dark when their dragon dies.
- Servers don't change. See [the Sleeper's Tomb](docs/reference/sleepers-tomb.md).

## Unreleased — The dead come back while you are away

- In a private world the timers of killed creatures stood still while nobody was in the zone. City guards take almost 11 minutes, so a city could stay without them for days of short visits. The timers now go on while you are elsewhere or the game is closed, as they already did on servers. Raid bosses count in real time too.
- Private copies are unchanged: nothing comes back there.

## Unreleased — The Commonlands

- East and West Commonlands are one zone now, The Commonlands, without a zone line between them. The ground, the road and the walls run on where the border was. Creatures, merchants, quests, doors, waters and music stand where they always stood.
- The old two are gone. Every zone line, travel spell and quest leads to The Commonlands, and characters who logged out in one of the old zones stand at the same spot of the new one.
- `/loc` also gives the numbers of the old zone, as guides have them. See [joined zones](docs/reference/joined-zones.md).
- Servers and games have to be updated together. A server on a computer without EverQuest needs `server-files.cmd` once more for the new zone.

## Unreleased — Streams run downhill

- The stream in Firiona Vie was a flat, dark sheet above eye level, and below it so clear that its bed looked dry. It runs downhill now: ripples and streaks follow its bends, it gets fast and white where it is steep, breaks at rocks and banks, and sprays where it falls.
- The same goes for the streams of the Lake of Ill Omen, Warsliks Woods, the Stonebrunt Mountains, the Great Divide, Hollowshade Moor and the Plane of Growth. See [streams](docs/reference/water.md#streams).
- No zone has to be prepared again, and servers don't change.

## Unreleased — The pink plate in Cazic-Thule

- The flat pink octagon under the bone fountain of the Temple of Cazic-Thule is gone. It was a stand-in picture in EverQuest's own files for something see-through, and did nothing. So is a blue strip reading TRANSPARENT on a floor in the Tower of Frozen Shadow. See [stand-in pictures](docs/reference/cutout-textures.md#stand-in-pictures).

## Unreleased — No sun inside

- Tunnels, caves and houses in outdoor zones, such as the East Commons tunnel, are dark inside by day. Daylight still falls in at mouths, doors and windows and fades over 10 to 15 m. Open canopies stay light.
- The sun no longer shines through ceilings onto floors and walls.
- Torches and lamps inside are strong by day too. Infravision and ultravision help inside at any hour.
- It is each player's own picture. Servers don't change, and no zone has to be prepared again. See [daylight](docs/reference/daylight.md).

## Unreleased — Trees stand where they belong

- In 29 zones, most of them in Kunark and Velious, trees stood too high or too low and their branches beside the trunk, because our first reading of EverQuest's files was wrong. In the Swamp of No Hope about 3,000 hung in the air. Each of these zones is read again by itself on your next visit, which takes some seconds more, once. Thousands of missing plants come back with it. See [trees taken apart](docs/reference/eq-extractor.md#trees-taken-apart).
- Trees that EverQuest itself had placed in the air are gone.
- A server on a computer without EverQuest needs `server-files.cmd` once more.

## Unreleased — Crystals, blocks and caves of ice

- The crystals of the Crystal Caverns, Great Divide, Western Wastes, Thurgadin and Siren's Grotto are ice: blue and cloudy with depth, cracks, rime on the edges and a sheen, a denser version of the blocks in Vox's lair. So are the icicles of Velketor's Labyrinth and Thurgadin and the columns between Iceclad and the Eastern Wastes.
- The ice blocks in the Dreadlands and the blue walls of its caves are the same ice. The picture on the walls no longer repeats.
- The frozen lake of the Dreadlands is smooth ice with long cracks, and snow drifts onto it from the shore instead of ending in a hard edge.
- The ice of crystals, blocks, caves and lakes takes far less work from the graphics card.
- Only the look changed. No zone has to be prepared again. See [dense ice](docs/reference/crystal-ice.md).

## Unreleased — The slime and the orb of Cazic-Thule

- The green slime of the Temple of Cazic-Thule and of Runnyeye is murky water with drifting algae now, instead of a flat bright picture. Its falls in Runnyeye run like other waterfalls.
- The ball of water in the temple, where the Avatar of Fear waits, is round and clear like crystal, bends the view, glints and lights the room around it. Inside one sees clearly. One swims in it as before.
- The water of Upper and Lower Guk, and the pools of Sebilis and Cazic-Thule that were still flat pictures, move, mirror and can be looked into like other water.

## Unreleased — Light and clear pools in the Hole

- Light falls in through the skylights of the Hole: a bright opening, a beam with dust in it down to the floor, and real light on what it meets. The painted blue funnels are gone. See [skylights](docs/reference/skylights.md).
- Shallow pools no longer look like holes. Their floor was drawn as water, and is stone now. This also covers Neriak, Paineel and the Temple of Cazic-Thule. See [beds](docs/reference/water.md#beds).
- No zone has to be prepared again, and servers don't change.

## Unreleased — Nobody walks under the ground

- About 60 creatures of the Twilight Sea, 45 of the Swamp of No Hope and some 30 in other zones walked or swam under the land, where nobody could see or reach them. They keep to the ground now, alone and on servers, and saved worlds are repaired when the zone loads.
- Six creatures of Velious, Luclin and Planes of Power that were listed under the ground, and two routes that led there, are corrected. See [under the ground](docs/reference/zone-populations.md#under-the-ground).

## Unreleased — Dark City of Mist and Temple of Cazic-Thule

- The City of Mist is always dark and gloomy, with thick mist that hides the far end of its streets. Torches, lightstones and eyes that see in the dark help. It still rains there, but no great storm comes.
- The sky over the Temple of Cazic-Thule is always dark, and so is the pool over the orb of the Avatar of Fear, which shone bright teal by day.

## Unreleased — Trees are solid everywhere

- One could run through the trees of the Burning Woods and 20 other zones of Kunark, Velious and later. Their trunks now stop players and creatures, and hide targets. Leaves and bushes stay open. Totems, posts, crates and barrels that were open are solid as well.
- No zone has to be prepared again. A server on a computer without EverQuest needs `server-files.cmd` once more. See [solid trees](docs/reference/solid-trees.md).

## Unreleased — Every dungeon offers a private copy

- Every dungeon now asks at its entrance: the open world or a private copy, for a single player, a group, a raid or a guild. See [the list](docs/reference/raid-copies.md).
- Nothing in a private copy comes back to life. Whoever enters one is locked to it for 12 hours, and the window says so before they go in. They may leave and come back as often as they like. A raid boss killed in it makes that 3 days, as before. The open world stays unlimited. Raid planes follow the same rule.
- The private lairs inside dungeons are gone, because their bosses are now in the copy of the whole dungeon. Nagafen's gate, the fire giants' gate, Vox's rock and the rock in the Hole are ordinary doors again. The crystals of bosses in open land stay.
- The window of lockouts also shows dungeons. Lockouts from the old lairs count for their dungeon.
- Hosts change the 12 hours with `copywait`.
- A click on an exit right after changing zones no longer gets lost.

## Unreleased — Sunset Home for game masters

- The 28 people of Sunset Home are back. 13 of them hand out what EverQuest's staff wore and used: 129 items, from the armor of Despair, Honor and the Seas to the Belt of Translocation. GM gear is free.
- On a server only GMs and those with the host's debug tools get in, and only for them the gear works. In a private world it is open to the player. See [Sunset Home](docs/reference/sunset-home.md).

## Unreleased — Game masters

- The host of a server can make characters Guides, Senior Guides or GMs: `gm <character> [guide, senior, gm or off]` in the server's window, or on the settings page. Others see the rank at the name and in `/who`.
- Players ask for help with `/petition` and report somebody with `/report`, which takes the last 30 lines of open chat along, and never tells, group, guild, raid or channel chat. The staff answers in a window (`/petitions`), the host on the settings page.
- The staff can read private tells only if the player picks them with `/sharetells`: whose and how far back, after a plain warning. Both sides of a conversation go along whole. The player hears who opens them and can take them back.
- The staff can find, go to and summon players, hide, warn, mute, freeze, send away, suspend and ban, call the dead back, bring corpses, and give back lost items. Each rank has its own limits, the server checks every command, and everything is written down. See [game masters](docs/reference/game-masters.md).
- Servers and games have to be updated together.

## Unreleased — What walls hide is not drawn

- Ground, buildings, trees and creatures behind walls, floors or hills are left out, inside buildings of outdoor zones as in dungeons. They are there in the same frame in which they come into view, and their shadows stay. F12 in debug mode shows what is left out. See [leaving out what is behind walls](docs/reference/wall-culling.md).

## Unreleased — Softer waterfalls

- Waterfalls are soft strands of water that one can see through, instead of a wall of hard flecks, with foam and drifting spray where they land. This goes for Chardok, Crushbone, Guk, Erudin, the Hole and all others with plain falling water. See [waterfalls](docs/reference/water.md#waterfalls).
- The water at the foot of Chardok's waterfalls no longer flickers. It moves, mirrors and can be looked into, like other water.

## Unreleased — Blizzards, thunderstorms and dust storms

- About once an hour each open zone gets a great storm of 5 to 9 minutes: blizzards where it snows, thunderstorms with great bolts of lightning elsewhere, dust storms in the deserts. They hide what is far away, but not what is near. Everyone on a server has the same storm and sees the same bolts.
- Graphics settings turn storms and lightning flashes down. Storms, rain and snow stay out of buildings and tunnels, but not from under trees and open canopies. Rain and snow also show before the calm water along shores. In debug mode `/weather storm` starts one. A server's host can ask `weather` when the next one comes. See [great storms](docs/reference/storms.md).

## Unreleased — Keys on the hotbar

- The main hotbar shows the key of each slot in its top right corner, and follows changes under Escape, Controls.
- The hotbar you choose with Page Up and Page Down stays the main one after zoning, dying, logging out and restarting. It used to go back to the first. With several hotbars its frame is always golden.

## Unreleased — Chardok's banners no longer flicker

- The lower part of the banners in Chardok flickered between light and dark, because their front and back were drawn in the same spot. Now each side shows only from its own side, in every zone that has such banners, fences or pools. No zone has to be prepared again. See [sheets back to back](docs/reference/texture-looks.md#sheets-back-to-back).

## Unreleased — No targets through walls

- Tab and the keys for the nearest player and villager no longer find anybody behind walls, ground or closed doors. In debug mode they still do. See [controls](docs/reference/controls.md#targets).

## Unreleased — Hornets of the burned forests

- Half of the roaming hornets of the Burning Woods now live in the burned forests of the southwest and roam all of them, also in worlds that were saved before.
- Eleven creatures of the Dreadlands and the Overthere and two hornets walked under the land, where nobody could see them. They are on the ground now. See [later zones](docs/reference/later-zones.md#changed-on-purpose).

## Unreleased — The meteorite in the Burning Woods smolders

- The meteorite in its crater is dark crust over glowing cracks now, on burnt ground. It lights the crater, smokes and throws embers, and the air over it shimmers. It is only a look and hurts nobody. See [the meteorite](docs/reference/meteorite.md).

## Unreleased — Creatures behind you cost less

- The animation of creatures out of view stops, unless their shadow could be seen. They come back into view in the pose they would have had. Blows, sounds and Terrorantula's legs are as before.

## Unreleased — Macros are quicker to write

- The text box of a macro suggests commands while typing, as the chat does, with /pause and /timer too. See [macros](docs/reference/chat-and-reports.md#macros).
- Duplicate, beside Delete, copies a macro with its icon.

## Unreleased — Abilities from debug mode stay

- What "Use all abilities" gives you stays when debug mode ends: every spell, song and ability of every class, your hotbars with them, and pets and buffs. Raised or lowered skills stay too. All of it lasts through zoning, logging out and restarts. To give it back, press the same button again, or Reset in the skill window.
- Without debug mode they cost what they normally do: mana, reagents, casting and reuse times. A spell that you never learned does not fizzle and takes no more mana than you can hold, so a warrior casts for nothing.
- On a server they also stay after the host has taken the debug tools back, and the server does not take them for cheating. See [abilities from debug mode](docs/reference/debug-abilities.md).

## Unreleased — See what the camera skips

- F12 in debug mode detaches the camera. A second one flies freely and shows what the main camera skips, hidden or in red, with the outline of its view, counts and the boxes that decide. On a server it needs the host's word, like all debug tools. See [the detached camera](docs/reference/detached-camera.md).

## Unreleased — Search the spell book by effect

- The search of the spell book also finds spells by what they do, in the usual words: charm, mes or mez, root, snare, slow, haste, stun, fear, nuke, dot, heal, invis, sow, port, rez, stats and resists such as "str" or "fire resist". Words can be combined, such as "group haste". Names work as before, also without apostrophes. See [spell book search](docs/reference/spell-search.md).
- The category Crowd Control no longer leaves out Charm, Mesmerize and others that stop working on high creatures.

## Unreleased — The fire giants are a raid for 12

- In the private copy of the Fire Giant Castle the giants are stronger: King Tranix, Warlord Skarlon and Magi Rokyl have 75% more health and hit two to four times as hard, their giants 25% more health and twice as hard. In the open world nothing has changed. See [raid tuning](docs/reference/raid-tuning.md).
- A creature that ran out of a test player's sight kept its fear and other spells forever. Their time goes on now.

## Unreleased — Flags that wait for the raid

- In a private copy whoever gives a flag stays as long as somebody is locked to it, also when it was empty for hours or the server was started again. Events that were already won, such as a ring of the Plane of Earth, stay won.
- Private copies of the Plane of Time each keep their own dead. Before, a new copy could begin without the gods beaten in the last one.
- Coirnav can no longer be hurt before his guards are dead, and events that wait for several creatures to die also notice when they die in the same moment. See [planar flags](docs/reference/planar-flags.md).

## Unreleased — Debuffs and buffs say all they do

- The text of a debuff now names every effect. New are blindness, which turns the view almost black, and poison, disease and curse with the counters a cure has to remove. An example is the Itraer Vius Touch in the Akheva Ruins.
- Buffs gained words too, such as for mounts, focus spells, weapon spells and seeing farther. So did what players do to creatures: calmed, distracted, missing attacks, hurting themselves.
- Items with a focus on range, reagents or bashing now say so. See [tooltips](docs/reference/tooltips.md).

## Unreleased — The dragons of the Arena keep time

- Nagafen and Vox do each of their moves at fixed times in the Arena, Vox always two seconds after Nagafen, whether or not somebody stands there. Each move has a chat line that never changes and that everybody in the fight gets. Two lines are new: one when the dragons are too close, one when their wounds are uneven. See [timed attacks](docs/reference/raid-timers.md).
- Their damage there is 60% lower and their health 22,000 instead of 25,000, so that a raid in ordinary gear can win once it knows the fight. The blasts for uneven wounds and for dragons too close are as deadly as before. In their lairs nothing has changed.

## Unreleased — Flags for the whole raid

- In a private copy everybody who is there gets the flag for a dead boss, also without a group. In the open world raid members without a group get it too, and so do groups that form only inside the plane.
- In a private copy whoever gives the flag, or leads on to the next boss, no longer leaves after a while. They are gone only when the empty copy has gone to sleep. See [planar flags](docs/reference/planar-flags.md).
- Rizlona's second form counts as a boss of the Tower of Solusek Ro, with a lockout like the others.

## Unreleased — Open water without a grid, and whitecaps

- Large waters no longer look like a grid of straight lines. Crests are curved, and they swell and die away.
- Waves break on open water, away from any shore: a few in clear weather on the ocean, more in rain, most in a storm, fewer on lakes. Everybody on a server sees the same ones. Shore foam is unchanged. See [waves](docs/reference/waves.md).

## Unreleased — Whole planes in private

- The Planes of Disease, Innovation, Valor, Torment and Tactics, the Crypt of Decay, the Bastion of Thunder and the Tower of Solusek Ro are whole private zones now, like Fear and Hate. The way in asks for the open zone or a private one, and all raid bosses of the plane are in the same one. The crystals inside are gone.
- Lockouts from a former lair count for its plane.
- Game and server have to be updated together.

## Unreleased — Not for sale

- Each item on a merchant's Sell tab has a "Not for sale" button. It keeps every item of that kind from all merchants and from auto-sell until it is clicked again. The character remembers it. See [merchants](docs/reference/merchants.md#prices).

## Unreleased — Settings stay as they are

- Turn radius and 20 other settings no longer go back to their first values after zoning. It happened after turning back from a zone line, and lasted until the game was started again.
- The camera keeps its distance in every zone and after a restart.
- Windows open as you left them, in every zone and after a restart: tabs, filters and sort orders of the spell book, journal, bestiary, guild, Bazaar, factions, skills, friends, advancement, loot rules, tracking list and icon pickers, the zoom of the map, and Compare in item windows. A search is still empty in the next zone.
- The unkillable switches of debug mode stay on after logging out.
- The window for picking an interface (`/ui`) stays where it was put after a restart.
- A settings file that was damaged, for example by a power cut, is replaced by the one before it. See [settings](docs/reference/settings.md).

## Unreleased — Merchants cannot be attacked

- Nobody can attack a merchant any more, in a private world or on a server, and merchants join no fights. City guards can still be attacked. See [factions](docs/reference/factions.md).

## Unreleased — Terrorantula's cloud

- Terrorantula swells with venom, and four seconds later a poison cloud bursts. Whoever is still within 25 m loses 45% of all health every six seconds until a poison cure ends it. Nothing but a stun in the first ten seconds breaks it off.
- He has 40% less health and hits 60% weaker in exchange. Knowing the fight now counts for more than gear. See [Terrorantula](docs/reference/terrorantula.md).
- His cloud, his venom and his forgetting come at fixed times, each with a monster noise of its own in the chat and the chat log. The words never change, so that other programs can follow them. See [timed attacks](docs/reference/raid-timers.md).
- Test players run out of the cloud and cure each other. Game and server have to be updated together.

## Unreleased — No thin lines across the ground

- Thin light lines no longer cross grass, sand and paths where two pieces of ground meet, as on the islands of the Ocean of Tears. They were the edge of a ground picture, not gaps. No zone has to be prepared again. See [how textures are drawn](docs/reference/texture-looks.md).

## Unreleased — The fire giants' castle

- King Tranix, Warlord Skarlon, Magi Rokyl and their 17 giants in Nagafen's Lair have a private copy of their own, for 12 players and with the usual lockout. A click on the castle's front gate asks for it.

## Unreleased — Raids of 24

- A raid holds 24 players in four groups. It held 72 before.
- A private raid holds 24 players too, and those of the small raids, such as Phinigel's, hold 12. The window at the entrance shows how many of them are inside.
- `/summonraid` brings 23 test players, and `/summonraid small` 11. `large` and `full` are gone.
- Game and server have to be updated together.

## Unreleased — Round hills and dunes

- The ground of the outdoor zones no longer has sharp points and edges. Dunes, hills and ridges are round, both to look at and to walk on. Ground beside walls, trees, buildings and shores stays as it was, and so do steep cliffs.
- Each outdoor zone is prepared once more on the first visit after this update, which takes some seconds. Players and servers have to update together, and a server without EverQuest needs `server-files.cmd` run again.
- Whoever logged out on the old ground stands on the new one. See [rounded ground](docs/reference/ground-rounding.md).

## Unreleased — No limit on players

- A server takes as many players as its computer can carry. It stopped at 12 before. The old `MaxPlayers` in `server.json` does nothing any more.
- `/who` and the list of traders in the Bazaar name everybody. They stopped at 255.
- Game and server have to be updated together.

## Unreleased — Private raids belong to a raid or guild

- The window at a raid's entrance shows which private copy you can join and how many are inside, such as "Join your raid (14 inside)".
- Each copy belongs to one raid, group or guild. A guest who was with another raid no longer leads everyone into that raid's copy. Whoever is removed is sent out, and whoever leaves has a minute to come back.
- Beating a boss locks you to that copy for 3 days. You can return to it until then, and to no other copy of the same raid. It keeps its dead and its corpses while it is empty and when the server is started again. No copy lacks bosses any more because of who clicked first.
- Guilds have private raids of their own. A new permission in the guild's ranks decides who may open one. Every member who comes to the entrance is then led there, also alone. In guilds that exist already, every rank that may remove members has it.
- The lockout window has one line for each raid.
- Game and server have to be updated together. Rules: [Private copies of raids](docs/reference/raid-copies.md).

## Unreleased — Test players stay down until the fight is over

- Test players who fell could stand up with full health in the middle of a fight, when their enemy was out of their reach for a moment. The ten seconds now begin when the fight is over.

## Unreleased — Terrorantula's loot

- Terrorantula drops 1 to 3 of twelve new items, two new consumables, 20 Terrorantula Silk, and his tarantula leg or heart. Among them: a dagger that lays eggs in wounds, a shield whose hairs blind enemies, a tunic that is left behind instead of its wearer, and a bag that stays with the dead.
- Their looks: five new low-poly models, and tinted EverQuest armor. See [the list](docs/reference/raid-gear.md).

## Unreleased — A settings window of any size

- Pull a side or a corner of the settings window to make it wider or higher. The text keeps its size, long pages show more lines and the themes lie more to a row. The size is remembered with the other windows of the character, for each shape of screen.
- The Controls page no longer makes the window wider than the other pages do.

## Unreleased — Themes can be clicked

- A click on a theme in the settings chooses it. Until now the settings window took the click as the start of a drag.

## Unreleased — Repopulate a zone

- `/repop` in debug mode brings back every dead creature of the zone at once, raid bosses too. The living stay as they are. On a server it needs the debug tools from the host, and everyone in the zone sees the creatures return.

## Unreleased — Out of the water

- Swim against a dock, a wall or a ramp and your character climbs out. It reaches edges up to a meter over the water, with every race. Until now nobody got over an upright edge, not even one level with the water.

## Unreleased — Themes for the interface

- Settings has a Themes tab with twelve looks for all windows, menus and the HUD: Old Norrath, Adventurer's Journal, Kelethin, Neriak, Kaladim, Felwithe, Cabilis, Ak'Anon, Velious, Plane of Fear, 8-Bit Quest and Clean Slate. A click changes everything at once.
- The look so far stays the default, unchanged. Every player on a server chooses for themselves. See [themes](docs/reference/ui-themes.md).

## Unreleased — Terrorantula is a raid boss

- Terrorantula in South Ro is now the raid spider of EverQuest II: level 50, 15 m high and 55 m from foot to foot, at his old place. He is meant for 24 players and comes back after three days.
- Every minute he forgets whom he hates. His venom stuns whoever holds him, about every 45 seconds, and a poisonous cloud hits everybody within 25 m. Warriors cannot taunt him, and he can only be stunned in the first ten seconds.
- His feet step on the ground as it is, and his body rises and leans with them. He strikes with his front legs, rears up to cast, and his legs give way when he dies.
- His legs no longer go into steep dunes, whether he stands, walks or was just summoned.
- He follows for 240 m instead of 60 m, and runs 10 m/s, halfway between a player on foot and the fastest bard.
- A player in the shape of a spider walks the same way. See [Terrorantula](docs/reference/terrorantula.md).

## Unreleased — The Barrel Barge lies in the water

- The Barrel Barge and the Muckskimmer no longer hang over the water. In the Oasis their top level is as high as the dock, and you walk straight onto it. Boarding by click or U puts you there too.
- The Pirate Runners' Skiff hung over the water as well and lies lower now. The Bloated Belly in Timorous Deep lies deeper, so that its deck is as high as the pier.
- Storm waves no longer wash over the decks of the barge and the Skiff. These ships ride up over the crests.

## Unreleased — Trees sway in the wind

- Leaves, branches and the tops of trunks move in the wind, gently on a dry day, harder in rain and most in a storm. Everybody on a server sees the same gusts.
- Trees that carry something to stand on, such as those of Kelethin, stay still, and so does everything one can touch.
- Escape, Graphics, Swaying Trees turns it off. See [wind](docs/reference/wind.md).

## Unreleased — Waves

- Large waters have waves. The larger the water, the higher they get, up to a limit for the open sea. Ponds and rivers stay flat.
- Clear weather leaves the sea a bit rough, rain makes it rougher, and in a storm the crests of the open sea reach about two meters and carry some foam. The sea takes about a minute to follow the weather.
- Waves run out before shores, piers and rocks.
- Swimmers, creatures in the water and boats rise and fall with them, and small boats tilt. Swimming, breath, boarding and steering work as before.
- Everybody on a server sees the same waves. They can be turned off in the graphics settings. See [waves](docs/reference/waves.md).
- The bed of the sea no longer shows as a green or brown reflection at the edges of the screen.

## Unreleased — The next zone loads before you get there

- Before you reach a zone line, the next zone loads out of sight, with its creatures and windows. This begins 30 to 100 m away: the faster you run, the earlier. Crossing then takes a fraction of a second and shows no loading screen. The same goes for doors and stones that lead to another zone, and for ships.
- Whoever is faster than the loading sees the loading screen only for what is still missing.
- Turning back frees the memory again. Only one zone at a time is loaded ahead.
- The picture stands still for less time at the crossing, because closed windows and far creatures follow right after it, and because the graphics card has drawn the new zone before.
- Cleaning up memory no longer holds up the picture for up to a tenth of a second now and then.
- The first zone that loads ahead after an update no longer freezes the picture for up to three seconds. The graphics card gets ready for it behind the first loading screen.
- Online, the guild window of the zone you left no longer gets in the way of the next one's.
- Whole raid zones still use the loading screen, because the game first asks which copy you want.

## Unreleased — Choose how far away creatures are animated

- Settings, Graphics has a new slider, Animation Distance, from 40 to 500 m. Creatures and other players further away than that glide without moving their legs. Your target and blows always show.
- The presets set it too: Low 120 m, Medium and High 140 m, Best 200 m. Until now it was always 120 m.
- A horse or drogmor stops its legs together with its rider.

## Unreleased — Every way out has its name on the map

- The portal to the Plane of Fear is named on the map of the Feerrott. So are other zone lines that are thin or stand above the floor.
- The books and stones of the Plane of Knowledge, the spires to the Nexus and other objects that lead to another zone are named too, once their expansion is open. A click on such a name sets a waypoint, as at a zone line.
- Where many names would lie on each other, only the mark is drawn. Point at it or zoom in to read the name.

## Unreleased — Tab targets twice as far

- Tab reaches creatures up to 140 m away instead of 70 m. The nearest in front of you still comes first, and a distant fight does not go before a creature close by.
- The smallest creatures show up to 140 m away instead of 120 m, so Tab never targets one you cannot see for its size.

## Unreleased — Ways up to the Planes of Hate and Sky

- Walking into the flame at the top of the spectres' tower in Oasis takes you to the Plane of Hate.
- A faint wind rises around the lone rock in the bay of East Freeport. Swimming into it takes you to the Plane of Sky.
- Both ask whether you want the open world or a private copy, like the wizards' spells, which still work.
- The Planes of Hate, Sky, Fear and Growth ask for level 46, by every way in and for test players too. Whoever is inside below that level wakes up outside of it.
- The crystal out of the private Plane of Hate leads to the foot of the tower. The private Plane of Sky has none: falling off its islands takes you to East Freeport.

## Unreleased — Raid bosses for 24 players

- No raid boss needs more than 24 players any more, and 92 smaller ones like Phinigel are made for 12. That is true for all 254 up to the Planes of Power, in the open world, in private copies and on a server. EverQuest's own numbers stay beside ours in the data.
- A boss that nothing stands in front of expects good gear from ordinary creatures. One behind a key expects the drops of the bosses on the way there. None needs the best gear of its time.
- Raid bosses cannot be stunned or put to sleep. Their own fears, stuns and charms last 8 seconds at most and leave you alone for 16 seconds after.
- A boss that flees no longer runs so far that it comes back with full health.
- `/summonraid small` brings 11 test players, for a raid of 12 with you.
- Tables and rules: [Raid tuning](docs/reference/raid-tuning.md). Game and server have to be updated together.

## Unreleased — Run straight into the portal to the Plane of Fear

- Nobody has to jump onto the sill of the portal in the Feerrott any more. Every race, from gnome to ogre, just runs in, from the front, from behind and along the pillars.

## Unreleased — Foam only where water would foam

- The white band along every shore is gone, and so is the thin line around trees, posts and hulls.
- Swamps, ponds and rivers have no foam. On sea beaches small torn patches run up, linger and dissolve, here and there. Big lakes have a faint version.
- The sea no longer shows inside small boats.

## Unreleased — Zoning starts right at the zone line

- The loading screen comes the moment you touch a zone line. "Preparing the zone for the first visit" is now part of it, instead of running while you stand at the line. Clicked doors, ships, deaths, private raids and teleports to a zone nobody has visited do the same.
- Nothing can hit you, and you do not fall or run on, while the screen is up. On a server the others see you leave at once, and creatures let go of you.
- If the zone cannot be prepared, or the server does not let you in, you come back to where you last stood, and the chat says why.
- Server and players have to update together.

## Unreleased — No more creatures on treetops

- Roaming creatures come up on the ground below the trees. In Feerrott and Toxxulia Forest most of them could come up on the solid roof of leaves, and in 18 other zones a few did.
- Creatures that a saved world left on a treetop go back to their own place when the zone loads.
- Whoever belongs up high stays there, such as the people of Kelethin. See [treetops](docs/reference/zone-populations.md#treetops).

## Unreleased — Dark treetops in giant forests

- Toxxulia Forest, Kithicor, Feerrott, Greater and Lesser Faydark and Nektulos have thick, dark fog at the tops of their trees. The trunks fade into it, and the sky is gone. In Greater Faydark it begins above Kelethin.
- Little sun comes through: a quarter of what it was. The days in Toxxulia and Feerrott are darker as a whole, too.

## Unreleased — The chat stays when you zone

- All chat lines stay through every change of zone, also after a death and in private raids. So do the scroll position, a half-typed line and what you typed before. Only logging out or quitting empties the chat.

## Unreleased — No animation speed slider

- The Animation Speed slider and its Copy Value button are gone from the options. Everyone walks and runs at the former default of 1.90x, whatever was saved before.

## Unreleased — The ring of fire in the Plane of Fear

- The flames end in uneven, see-through tips instead of a straight line.
- You swim in the fire, up to its top, as slowly as in lava. It burns as before, and nobody drowns in it. Swimming out high up ends in a fall.
- Creatures that hunt you swim up after you. The fire does not hurt them. The same holds on a server and in private copies.

## Unreleased — The portal to the Plane of Fear bleeds

- Thick blood pours down the portal in the Feerrott, over its sill and out onto the ground. Screaming faces and hands press through it from behind and sink back.
- The eye above it is bloodshot and looks about. Eye, blood and a red light on the stones pulse with a slow heartbeat.
- Details: [the portal to the Plane of Fear](docs/reference/fear-portal.md).

## Unreleased — EverQuest's files inside the project

- A game that runs from the project folder keeps the prepared EverQuest files and zones in `eq-files` there, left out of GitHub. Copies that have them in `%APPDATA%\CampCheck` go on using those, and so does the installed game. See [where the files are](docs/reference/packaging.md#where-the-files-are).

## Unreleased — A window for your factions

Press R, use the Factions button on the character sheet or type `/factions`. The standings that changed last come first, with how much and how long ago, and those of the latest kill are highlighted. The top shows which faction your target, or your last one, belongs to and what killing it changes. All lists every faction, and the search looks through all of them. Hover a faction to see what its number is made of and who in the zone belongs to it.

## Unreleased — Chat colors

- The settings have a Chat tab with the color of each kind of chat line and of item links. Each can go back to its default, or all at once.
- Every character keeps its own colors, and `/ui` copies them with the rest of the interface.

## Unreleased — The sky behind the fire

- Clouds, sun, moon and stars no longer vanish in the hot air over a fire. The same goes for the sky seen through ice and water.

## Unreleased — Faction messages you can see

After a kill, the chat now says first who died and how much experience you got, then which standings changed, then the loot. Before, the faction lines came first and got lost above the loot and the sales. They are green now and have their own kind, Faction, which each chat window can show or hide. A kill that gives no experience is named as well.

## Unreleased — The last creatures without their own class data

- 32 summoned pets of the Plane of Sky and 12 people of Neriak and Halas now have the class, resists, mana and spells of their source. The game had guessed their class from their names, or taken it from the guild they train for.
- Every creature with data from Kunark to the Planes of Power had its class already. See [mob classes](docs/reference/mob-classes.md).

## Unreleased — Vox heals in the Arena too

- Lady Vox heals herself in the Arena as in her lair, with the same spells and the same 2,300 mana. A complete heal gives her 40% of her health and throws off the balance with Nagafen, so empty her mana early and keep it empty.
- On a server a creature has one pool of mana for everybody. Until now a spell that drained it only worked for the player it was fighting.
- An enchanter among the test players drains her first.

## Unreleased — Icons of buffs and debuffs

- Buffs and debuffs cast by creatures, pets and items show the icon of their spell, in the target window and everywhere else. Before, they all had the same shield or bolt.
- Stuns from a bash, Disarm, Sneak, Hide and the weakness after a resurrection have an icon too.

## Unreleased — Health and mana below names

- The names over creatures no longer have health numbers. Thin bars below the name show health, and mana for those that have some. They follow the look chosen under Escape, Graphics, Bars.

## Unreleased — Con colors

- Creatures can be gray, and all seven colors follow EverQuest: red is 4 or more levels above you, yellow 1 to 3 above, white your level, dark blue 1 to 5 below, then light blue, green and gray. Where those three begin depends on your level.
- Gray creatures give no experience and no practice, green ones half the experience, light and dark blue ones all of it.
- Creatures at the lower edge can give a little more or less than before. From level 61 on, more of them are worth full experience.
- The names of all creatures and townspeople over their heads always show their con color, not only the target's. They follow when you gain a level. Names of players, their pets and test players keep their colors.
- Creatures leave you alone only if they are gray to you and below level 18, as in EverQuest. From level 18 on, hostile creatures attack however high your level is. Before, everything 6 or more levels below you ignored you. Sitting still provokes the low ones too.
- Table: [Con colors](docs/reference/experience-and-death.md#con-colors).
- Game and server have to be updated together.

## Unreleased — Private raids

- Nagafen, Vox, Phinigel and Master Yael can be fought in private. Click the portcullis of Nagafen's lair, the rock in front of Vox's tunnel, the new crystal in the water beside Phinigel's chamber, or the rock at the bottom of the Hole, and choose Private. Your raid or group clicks the same entrance and joins you.
- Only the boss is in there, and it waits until somebody comes close: halfway over Nagafen's bridge, or the mouth of Vox's room.
- Whole raid zones ask on the way in, and their private copies are complete: Fear, Hate, Sky, Veeshan's Peak, Growth, the Temple of Veeshan, the Sleeper's Tomb, Vex Thal, and in the Planes of Power Terris Thule's lair, the Temple of Marr, the elemental planes and the Plane of Time.
- Crystals near the single raid bosses from Kunark to the Planes of Power lead to private copies as well: from Trakanon and the roaming dragons over the Avatar of War, the Emperor of Ssraeshza and Seru to Solusek Ro and the Zeks. They have only been tried in stand-in zones.
- The prismatic egg leads to a private Arena. There the lockout is each character's own.
- In the Arena both dragons go for players who have not beaten both of them in their lairs before anybody else, and hit them four times as hard. No taunt helps. Beating each once is enough for good.
- After a victory the egg of the open world stays dark for 3 days instead of one.
- The rock at the top of the ramp to Lady Vox now offers the private lair. It was on another rock, far from her.
- The crystals of the later raid bosses stand in better places. Many were in walls, in the air or beside creatures that attack.
- A likely cause of rare crashes while a zone loads is gone.
- Raid bosses attack players of any level. Nagafen, Vox and other bosses below level 60 ignored characters who were 6 or more levels above them.
- After a victory everybody who was there is locked out of fighting that boss in private for 3 days. Lockouts end 2 hours early, so raids can keep to the same hour.
- New window: Lockouts. It shows the time left on each and the day and time when you may return. Open it with the button at the top of the character sheet, with I, or with `/lockouts`.
- A crystal beside the arrival point leads out of private raid zones and the private Arena. The bosses of the open world are as before.
- Hosts can change the wait with `raidwait` and set a limit with `copies`. There is none at first.
- More raids follow. Rules: [Private copies of raids](docs/reference/raid-copies.md).
- Game and server have to be updated together.

## Unreleased — A fight for two halves of a raid

- In the Arena, Nagafen and Vox have their own moves instead of those from their lairs: a breath in a cone that splashes on everybody near, a head that snaps around to breathe at somebody else, a wing buffet and a tail rake. Hiding under the belly no longer helps.
- Closer than 30 m to each other, or with more than 2% between their health, they strike the whole raid harder and harder until that ends.
- They no longer leave, and they follow wherever they are led. After a lost fight they heal and wait for the next raid, whoever that is.
- Both have a lot to say: when the egg is touched, during the fight, and when they escape from their lairs. Listen for hints.
- A raid of test players splits into two halves by itself.
- The prismatic egg is semi-transparent, has fewer and larger faces, and no longer has a name above it.
- The fights in their lairs are as before. Rules and numbers: [Nagafen and Vox in the air](docs/reference/dragon-flight.md#their-moves).
- Game and server have to be updated together.

## Unreleased — Pick up coins

- A click on your money in the character window, or on either amount in the bank, asks how much platinum, gold, silver and copper to take. The coins then hang on the pointer.
- Click the ground to drop them, another player to trade them, a creature to give them, or the bank to store them. A click on your money or Escape puts them back.
- Dropped coins lie there as the same small bag as everything else, and whoever picks it up finds out what is in it.
- Game and server have to be updated together.

## Unreleased — Nagafen and Vox, together

- Lord Nagafen and Lady Vox no longer die in their lairs. Beaten, they fly out through the hole in the ceiling and leave a large iron chest with the loot. Click it to open the loot window.
- A prismatic egg stands in the gate of the Arena. Characters who have beaten both dragons can click it. Both fly in, circle once and wait over the platform, and then have to be fought at the same time. Kills from before this update do not count. Debug mode opens the egg for everyone.
- Rules and choices: [Nagafen and Vox in the air](docs/reference/dragon-flight.md).
- Game and server have to be updated together.

## Unreleased — Flat ladders are run up

- Ladders of 65 degrees or flatter, such as the leaning one in Permafrost, are run up and down like a hill instead of climbed. There are seven: in Permafrost, both parts of Guk and Ak'Anon.
- Ladders also work after a teleport and for a brand new character. Until now nobody could climb in a zone they had entered that way.

## Unreleased — Invisible players look ghostly

- Under any invisibility, including the ones against undead and animals and the Hide skill, your character turns paler and partly see-through, with slow wisps and no shadow. Gear, weapons and mount too.
- Others see it as well, if they can see you at all. Who can see whom has not changed.
- Game and server have to be updated together.

## Unreleased — Set up another computer with one file

- `new-computer.cmd` installs Git, .NET and Godot where they are missing, gets the project, puts EverQuest on the desktop and starts the game. See [new computer](docs/reference/new-computer.md).
- **Game Files** takes two EverQuest folders from different places, such as EverQuest Legends and Project Quarm. They used to have to lie side by side in one folder.

## Unreleased — Give yourself any effect in debug mode

- The debug window (F8) has a tab "Effects" with every buff and debuff of the classes, items and creatures. Search by name or by what an effect does, and filter by buff or debuff, type and source. "Remove all" ends them again.

## Unreleased — Frozen in real ice

- The ice blocks in Permafrost are solid, clear ice instead of a painted box. You can see the goblin and the two barbarians frozen inside, bent and shifted as through a thick chunk, with rime on the edges and faint clouds and cracks within.
- The block with the crown, axe and armor in Icewell Keep is made the same way.

## Unreleased — Buttons for loot actions

- Auto-loot, auto-sell and auto-destroy are buttons on each row of the loot window and of the item rules, instead of a dropdown. A click on the lit one turns it off.
- The item rules no longer jump back to the top when you set one.

## Unreleased — Nobody gets stuck in a lift

A lift that catches you, such as the arm of Kelethin's lifts, now puts you on the nearest safe spot above or below. This also frees characters who are already stuck in one.

## Unreleased — Melody goes on in the next zone

- Melody and the song being sung no longer stop when you change zones, on foot or by any teleport. So the running speed no longer fades after zoning either.
- Selo's Song of Travel keeps its levitation, invisibility and speed while Melody goes round. The next song used to end all of it, and Selo's Accelerando replaced it. Harmful songs and attacks now end only the invisibility.

## Unreleased — Focus items for every class

- **Items that strengthen pets work.** Wear one while you summon, and the pet keeps the bonus: the four Staffs of Elemental Mastery, Broom of Trilon, Shovel of Ponz, Torch of Alna, Stein of Ulissa, Encyclopedia Necrotheurgia, Gloves of Dark Summoning and Symbol of Ancient Summoning. The item card says what each one adds.
- Focus items for more damage no longer strengthen area spells, and now strengthen blasts that also stun.
- Affliction Haste and Affliction Efficiency also quicken and cheapen slows and other harmful spells without damage.
- Shields with Furious Bash make a creature angrier at you, and Innoruuk's Sarcasm makes it less angry.
- When you heal or bless a friend's pet, your own focus items count and not those of its owner.
- A critical blast no longer multiplies what a focus item adds.

## Unreleased — A drum makes Selo's faster

- Instruments now also strengthen running songs, runes, spell shields and endurance songs, as in EverQuest. Selo's Accelerando at level 50 makes you 65% faster by voice, 117% with the Singing Short Sword and 130% with a common drum. The group runs along, up to 128% faster.
- A song's card shows what it gives with the instrument you hold: speed, armor, attributes, resistances and more.
- Selo's Consonant Chain slows a creature's attacks by its own amount again, not as much as its feet.

## Unreleased — Area songs leave guards alone

- A bard's area songs no longer hit city guards, unless the guard is already fighting you, your group or raid, or one of your pets. So you can walk into a city singing. A song aimed at a guard still hits it.

## Unreleased — Dots on the maps follow the zoom

- The dots of creatures on the mini map and the full map are 4 pixels wide furthest out and grow to 15 pixels closest in. Small dots are as easy to point at and click as large ones.
- The red ring of your target and the ring of the creature you follow keep their size.

## Unreleased — Bard songs hurt at once

- A bard's damage song hurts as soon as it lands, if it isn't resisted, and every six seconds from then on. Singing it again only makes it last longer, with no extra damage.

## Unreleased — What your coins weigh

- Point at the money in your inventory to see how much it weighs, in all and for each kind of coin.

## Unreleased — Night vision from the first moment

- Night vision from your race, worn items and lasting spells already shows at character select and in the zone behind a wormhole. The world no longer jumps from dark to bright when you enter. The brightness setting counts there too.

## Unreleased — The Bestiary scrolls again after you change tabs

- Loot, spawns, abilities, factions and goods could stop scrolling after a click on another tab, until you chose another creature.

## Unreleased — Instruments at full strength

- Instruments strengthen bard songs by EverQuest's own numbers: a common lute or horn doubles a song instead of adding half, and the best ones reach 2.4 times and more. A low instrument skill no longer weakens them.
- Everything counts that did so in EverQuest, such as mandolins, the Singing Short Sword and some armor.
- The item card shows it ("Brass songs ×2.3"), and a song's card shows what it takes every six seconds with what you wear.
- Angstlich's Assonance hurts for a minute, not 18 seconds.

## Unreleased — The chat says what hit whom

- Every line about damage names its source: "Chords of Dissonance - 13 damage to orc centurion" instead of "orc centurion · DoT -13". This goes for spells, songs, item effects, damage shields, pets and weapon skills.
- Heals, misses and damage to you and your pet do the same, such as "orc oracle's Light Healing - 31 healing to orc oracle" and "orc centurion missed Mani."
- What other players and their pets do starts with the player's name.
- **Show labels** in the Filters menu of a chat window hides the "[Combat]" in front of each line.
- Some blows and heals had two lines, one with the spell and one with the number. They have one now.
- Servers and games need to be updated together.

## Unreleased — Faster race switching

- Another race on the create screen appears much sooner. All races are made ready in the background while you are at character select, and stay ready while you create a character.
- A race you click before it is ready goes to the front of the line.
- The area around a new character is smaller, with the mist closing at 46 m instead of 60 m. The game keeps these areas on disk, so only the first visit ever to a zone has to cut them.
- Entering the world lets go of all of this again. Quitting while races load does not wait for them.
- A new character's starting point was sometimes saved as the middle of the map. It is now where they stand.

## Unreleased — Target windows can be resized

- Pull the left or right side of the player, target or target's target frame to make only the bars longer or shorter. A corner still scales the whole frame.
- The Extended Targets window resizes in width and height by itself. Text and rows keep their size, and more height shows more targets.
- A frame that is snapped above or below another window takes its width without larger text.

## Unreleased — Snapped frames no longer cover the target's effects

- A window snapped above or below the target frame leaves room for the effect icons. Groups you already made correct themselves.

## Unreleased — Windows snap only with Ctrl

- Hold Ctrl while you drag a window to snap it to another one. Without Ctrl nothing snaps. Ctrl still pulls a window out of its group, and it can snap somewhere else in the same drag.
- A bag that is snapped to another window no longer gets larger or smaller slots. It stretches along the edge by whole rows or columns. Bags that were already snapped go back to normal slots by themselves.

## Unreleased — Ladders work with the debug tools on

- With debug mode on, no ladder could be climbed. Now they can, except while you fly.
- Holding jump while you swim or leap at a ladder no longer makes you miss it.

## Unreleased — Creatures on the mini map no longer flicker

- With the mini map at the top edge of the screen, everything marked on it flickered while you ran south, and at the left edge while you ran east. The full map could lose its marks when part of it was off the screen.
- The zoom of the mini map has room for 0.25x. It read 25x.

## Unreleased — Levitation floats

- Levitation keeps you about a meter above the ground or the water, with a slow sway. You drop lower to fit under a door.
- Rising ground does not lift you. Running up a hill you come down to it, and once you stop or reach the top you are slowly pushed up again.
- You glide into motion and glide on for about a meter after you let go of the key. Jumps are as high as before but slower, and off an edge you drift down a meter a second until you float again.
- Down a hill you do not follow the slope. You glide out over it and lose height slowly.
- On a server the others see you float. Servers and games need to be updated together.

## Unreleased — Bestiary

- Press **Y** for a book of every creature in every zone, open from the start. Search by name or by what they drop and sell, and filter by zone, expansion, kind, class and level.
- Each creature shows its model, its spawn places on a map with coordinates, its respawn time, its placeholders with their chances, its loot with drop chances, its spells and abilities, its faction, its quests and what it sells.
- Creatures that a quest, an event or a fight brings say so, with the exact spot on the map where the script names one.
- A click on a place centers the map there. In the zone where you are, Set waypoint leads you to it.
- `/bestiary` opens it at your target, `/bestiary name` searches.

## Unreleased — Free spells and songs up to level 20

- Every class learns its spells and songs by itself up to and including level 20. From level 21 on they come from scrolls, as before.
- Existing characters get the ones they lack the next time they enter the world.
- New spells go to free slots of the first hotbar. New characters no longer start with scrolls, because they know those spells already.
- Guild merchants show what will come with a level, and do not sell it to you.

## Unreleased — Kunark's missing creatures

- 13 Kunark zones had empty stretches. 506 creatures now live there, such as the roamers east of the Lake of Ill Omen and more drachnids along the stream in Firiona Vie.
- In every zone, creatures that wander a shared route at random no longer all start at the same end of it. They spread over the whole route from the start.

## Unreleased — The Maiden's Voyage sails on

- The Maiden's Voyage opens its sails once when it leaves, sways gently under way, and folds them at the next pier. Before, it opened them again every two seconds.
- The Icebreaker had the same fault with its paddle wheel. It now lowers the wheel into the water once, turns it under way and lifts it again at the shore.

## Unreleased — Windows that snap together

- Hold Ctrl, drag a window near an edge of another one and let go: it lies against that edge and takes its width or height. An outline shows where it will go. This works for chat, hotbars, bags, frames, the maps and all other windows.
- Windows that are snapped together move as one, and pulling one to another size takes its neighbors along.
- Hold Ctrl while you drag to move one window out of its group.
- The compass, the experience bar, the cast bar and the performance strip only snap above or below other windows.
- Groups belong to each character, and `/ui` copies them too.

## Unreleased — HUD windows reach every edge

- With UI Scale below 100%, the mini map, compass, FPS and the other HUD windows stopped short of the right and bottom edges. Above 100% they could leave the screen. They now reach all four edges at any scale.
- A mini map that was already pushed as far into the corner as it went is in the corner now. The other windows stay where they were.
- In the interface editor (K), the frames, the mini map and the compass keep their shape when resized. They could get an empty rim before.

## Unreleased — Dropdowns, toggles and sliders in the game's own look

- Every dropdown, toggle, check box, slider, scroll bar and number field now has the dark and gold look of the windows, and so do the menus of the chat and of text fields. The text in an open dropdown is as large as in its field.
- Long lists in windows show a scroll bar beside them.

## Unreleased — The mini map zooms out further

- The mini map has three more steps out: 0.75x, 0.5x and 0.25x. The last shows four times as far as before. Tracking still reaches only as far as your skill allows.
- On the round mini map, a click in the middle of the + button zooms in. Before, it took hold of the map's edge instead.

## Unreleased — An options button

- A gear in the bottom right corner opens the same menu as Escape, without closing windows or clearing your target. Drag it anywhere you like.

## Unreleased — Icons for macros

- Click the picture beside a macro's name to choose its icon from everything there is: all spell and item icons, portraits of creatures, races and classes, places, guild crests, signs and symbols. The list has groups and a search.
- The icon shows on the hotbar, in the tooltip and in the list of macros.
- The first start with `play.cmd` copies the new pictures from your EverQuest installation once.

## Unreleased — Your target on the map

- The creature you target has a red ring on the mini map and the full map, whatever your class, with or without Tracking.

## Unreleased — All bags at once, and no filled bags inside bags

- B opens every bag in your inventory, and closes them when all are open. If you already use B for something else, it stays there, and you can give the bags another key under Escape, Controls.
- Only an empty bag goes into another bag. In there it cannot be opened or filled until you take it out.
- If you already have a filled bag inside another one, nothing in it is lost. Take the inner bag out to open it.
- A bag opened for the first time goes beside the others instead of on top of them.

## Unreleased — A key for macros, and a search for keys

- L opens and closes the macros. If you already use L for something else, it stays there, and you can give Macros another key under Escape, Controls.
- Escape, Controls has a search at the top. Type a key, such as F7, or what it does, such as target.

## Unreleased — A faster start

- Levels 1 to 10 take half as long as before, and levels 11 to 20 a quarter less. From level 21 on nothing changes. Kills and quests both count, and your characters keep their level and progress.
- Update the game and the server together: older ones no longer connect with each other.

## Unreleased — See what a new level brings

- A new level shows near the top of the screen how your health, mana and other stats grew, and which abilities, skills, spells and songs are new. Point at one for its description.
- It fades after 5 seconds, but stays while the pointer is on it. A click closes it at once. Drag it anywhere you like.

## Unreleased — A UI for each character

- Window places, hidden windows, frames, maps and chat windows now belong to each character. Existing characters start with what they had together.
- `/ui`, or Character UI in the interface editor (K), lists all characters of this computer. Click one to see its UI on your screen at once, then Keep or Cancel. Hotbars take over the places and looks, never what lies on them.
- Default in that list marks the UI that new characters start with. Without one they start like the character you played last.

## Unreleased — Coins beside money

- Every amount of money has a small copper, silver, gold or platinum coin beside it: in all windows, prices, tooltips, quests and chat, also in what players and creatures say.
- Amounts go from platinum to copper, such as 1p 2g 3s 4c.

## Unreleased — Five new looks for the bars

- Health, mana, casting, experience, loading and every other bar come in five new looks: polished glass, gold frame, living liquid, carved stone, and slim and slanted. Choose one under Escape, Graphics, Bars. Gold frame is the first one, and Plain brings the old bars back.
- Lost health stays pale for a moment before it drains, and health under a quarter pulses.

## Unreleased — Sitting and crouching hold still

- Your character sits, crouches or kneels down once and then stays there, instead of doing it over and over. Other players and creatures do the same.
- Moving while crouched has steps of its own.

## Unreleased — A better looking world, with graphics presets

- Bloom, sun rays, contact shading, bounced light, light in the air around fires, water that mirrors the shore, richer colors, smoother edges and farther sun shadows. Each can be turned off in Escape, Settings, Graphics.
- Presets there: Low, Medium, High and Best. You start with High. What you change by hand stays as your own mix.
- See [graphics](docs/reference/graphics.md).

## Unreleased — Items onto a container

- An item dropped on a container's icon goes inside, dragged or clicked, in the inventory and the bank. It changes places with the container only when it cannot go in.

## Unreleased — Target rings follow the ground

- The ring around your target bends with slopes, steps and walls instead of cutting into them. On lifts and ships, in deep water and high in the air it stays level at the feet.

## Unreleased — A chat that is easier to tidy

- Right-click a line in the chat to hide all lines like it, hide its kind, or move its kind to a window of its own or another one. Hidden lines brings them back.
- Routine lines are left out from the start: sitting down, auto attack going off, misses between others and the like. Each chat window can show Everything, Normal or Quiet. Quiet also leaves out the single blows and what did not work.
- The same line again no longer fills the chat. It counts on instead: "Your target is too far away, get closer! (×5)".
- Drop a chat window on another to make tabs of them. A tab is marked when something new comes in. Pull a tab out to get the window back.
- The log file still has every line.

## Unreleased — Dropped bags lie at your feet on a server

- Whoever dropped a bag on a server right after a teleport could find it lying where they had been before, out of everybody's reach. The server now learns where you stand before it hears of the bag.

## Unreleased — A tombstone for your corpse

- When you die, a tombstone on the map and the mini map marks where your corpse lies. It vanishes when the corpse is fully looted.

## Unreleased — The cursor stays when you zone

- Crossing a zone line with a mouse button held down no longer hides the cursor until the next click.

## Unreleased — Names in con colors

- The name of the creature you target takes its con color, over its head and in the target window, and gets its usual color back afterwards. Names of players keep theirs.
- The outline and the ring in con color also follow when the target's level changes.

## Unreleased — No more frozen others after a stall

- When a player's game stood still for a moment on a server, for example while a zone loaded, the server took the connection for a slow one. For a while it then sent that player no movement of creatures or other players. It no longer does.

## Unreleased — Chat windows with ready filters

- The + on a chat window offers Combat, Talk, Group and raid, Loot and quests, System or an empty window. The new one opens in a free spot and takes those lines out of the window you clicked. Closing it gives them back.
- `/newchat Combat` does the same, with any of these names.

## Unreleased — Creatures on every lift

- Creatures now take the lifts of Paineel, the Acrylia Caverns, Echo Caverns and the Plane of Knowledge too, after you or on their way home.
- One of Kelethin's three lifts left them standing below. That is fixed.
- When you leave upward with a spell, creatures no longer walk up through the air after you.

## Unreleased — Level in the target window

- The target window shows the level of your target, in the color of how hard it is for you: green, light blue, blue, white, yellow or red.
- On a server, a creature whose level a quest changes now has the new level in every player's game.

## Unreleased — Aviaks run again

- Aviaks no longer jump on the spot, arms in the air, while they move slowly. Their model has no walk, so they now run slower.
- The old dragons and wurms, such as Lord Nagafen, no longer leap over and over while they run.

## Unreleased — Auto attack answers at once

- Weapons get ready between fights and while you close in. Before, every fight began with what was left of the wait from the last one.
- Auto attack reaches 1.5 m farther at creatures on the move and farther to the side, and still swings for a moment after you lose range or facing. Other players are not affected.

## Unreleased — Quieter chat

- Using an ability, spell or `/shield` before it is ready no longer writes a line in the chat. The hotbar still shows the time left.
- Boss shouts, what a ship tells its passengers and the refusal of Debug Mode are written once instead of twice.

## Unreleased — Shorter merchant lists

- The merchant window shows one line for each item, with name, price and buttons. Stats and descriptions are in the tooltip.

## Unreleased — Large raids on a server gather faster

- The server sends the list of a raid once, after all the changes of a moment, instead of again for each person who joins. With 71 test players this flooded the connection, and on a busy computer the raid took twice as long to gather.

## Unreleased — Quitting

- Quit no longer hangs with endless "Leaked instance dependency" lines after you looked at characters in several zones. The zones kept ready behind character select are deleted first.
- Should the engine still not end within 8 seconds of saving, the game closes itself.

## Unreleased — Give anything to anyone, and multiquesting

- Click any creature with an item, also a No Drop one: a window with four places, coins, Give and Cancel opens. What the creature has no use for goes straight back into your inventory.
- A creature keeps what one of its quests still needs. Anyone can bring the rest, and whoever completes the set gets the reward.
- Small pictures under a creature's name show what it holds.
- Game and server have to update together. See [quests](docs/reference/quests.md#giving-and-multiquesting).

## Unreleased — Items in their own windows

- Right-click an item anywhere, also a link in the chat, to open a window with all about it. Open as many as you like.
- Your own items have a button there to use, read, scribe, eat or drink them. A right-click no longer does that at once. Hotbars work as before.
- Bags still open with a right-click. Shift and a right-click show what the bag itself is.

## Unreleased — Melody in the song row

- Bards choose their Melody in the song row above the hotbar. It is no longer in the character sheet, and it is always there, also while nothing plays.
- Click a slot to pick a song from the spell book, or drag one there from the book or a hotbar. Drag a song to another slot to change the order. Right-click removes it.
- Play and Stop are beside the slots. A song sung by hand that is in no slot stands next to them until it fades.

## Unreleased — Starting gear, and equipment to look at

- A new character begins with a simple weapon of the class and a cloth shirt instead of a full set of armor. Food, water, scrolls and the guild note stay. Characters that exist keep what they have.
- The create screen has five buttons that show the character in better and better equipment: Newcomer, Adventurer, Veteran, Champion and Legend. Legend needs an open expansion. It is only to look at, and comes off when the character enters the world.
- A server takes a new character only with the starting gear, also in the bags. Game and server have to be updated together.
- See [create a character](docs/reference/character-select.md#create-a-character).

## Unreleased — Empty equipment slots

- Empty slots are at half opacity. While you move an item, the slots it can go to light up.
- Empty slots in the character window show a grey picture of what goes there, from EverQuest's own item icons: cloth armor, plain jewelry, a sword, a shield, a bow and an arrow. The slot's name is inside the slot and makes room for a worn item. The window with another player's gear looks the same.

## Unreleased — Fewer hints

- Character select no longer explains dragging and scrolling under Enter World.
- 34 texts that explain how to click, drag or press something are gone from windows, menus, tooltips and chat. The help window (F11) still has the keys and commands.

## Unreleased — Readable character list

- The dark shade behind the character list reaches past the end of the text and grows with the screen. Zone, level, race and class are brighter, with a dark edge.

## Unreleased — Clearer numbers and a tidier character sheet

- In every tooltip whatever adds something is green with a plus, and whatever takes something away is red with a minus: items, spells, songs, abilities and buffs. In a comparison with worn gear green still means better, so a shorter delay is green.
- Each number on the character sheet has a normal tooltip that lists all it is made of: race, class, points spent at creation, every item and spell, alternate abilities and limits. The parts add up to the number. Something that a stronger one of its kind outdoes is there in brackets.
- The character sheet has no header, footer or hints anymore. Skills, Loot, Book and Journal are in a row at the top right, beside the X. The city stands below the name, and any empty part moves the window. Destroy, which was called Delete, is right above the inventory slots.
- Every "are you sure" question has the box "Never ask again". Options, Gameplay lists the questions and turns them on again. Deleting a character still needs its name. See [questions](docs/reference/questions.md).
- The empty "Never ask again" box can be seen. It was as dark as the window.

## Unreleased — Vah Shir

- Vah Shir wear their armor: cloth, leather, chain and plate, on players, townspeople and others online. EverQuest has no robes or helmets for them.
- Their weapons go through the fist and point forward instead of along the wrist.
- The Beastlord has EverQuest's own moving picture on the create screen. The next start copies it and the armor from the EverQuest install.
- Where a Velious texture is missing, the body shows the older armor again instead of none.

## Unreleased — Smooth textures

- Characters, creatures, gear, doors and zones no longer show pixels. The game redraws EverQuest's small pictures larger, with smooth curves and sharp edges, while you play.
- Escape → Graphics → Textures offers five looks: Redrawn, Crisp, Soft, Classic smooth and Original pixels. A change shows within seconds, without a restart. See [texture looks](docs/reference/texture-looks.md).

## Unreleased — Shadows from fires and lamps

- Fires, lamps, torches and lightstones throw shadows, also those of other players. Only the nearest few do, and they fade in and out.
- Escape, Settings, Graphics, Light Shadows sets how many, 4 at first, or turns them off.
- Places with many fires run faster: the shimmer over far fires no longer costs time.
- See [fire and light](docs/reference/fire.md#shadows).

## Unreleased — Hide your helmet

- Click the small light beside the head slot in the character window to hide or show your helmet, for yourself and for everybody else. It is lit while helmets show.
- The helmet stays on with all it gives. Each character keeps the choice, on servers too, and their corpse follows it.
- A helmet with a spell of its own is now used from a hotbar, because its right-click hides it.

## Unreleased — Bags on the ground, and counting with the wheel

- Whatever players drop lies there as the same small bag, without a name. Nobody sees what is in it before picking it up.
- What is picked up from the ground comes on the pointer, not into the inventory. It stays there through zone changes and lost connections until it is put down.
- Shift and the mouse wheel over a stack: down takes one on the pointer, up puts one back.
- Game and server have to be updated together.

## Unreleased — Faces on the create screen

- Nobody wears a helmet while being made, so the face can be seen. The helmet is on in the game and at character select.

## Unreleased — Epic weapons, touched up

- The mist of the beastlord's claw follows its blades, and the magician's sparks stay at the gems of the Orb of Mastery. Orbs and smoke are smoother from up close.

## Unreleased — Cheating

- The game protects level, experience, health, mana, coins and run speed against memory editors, and notices Cheat Engine and similar tools inside itself. It looks at nothing else on the computer.
- A server refuses blows, spells and jumps that are impossible, and compares every saved character with what it can have earned.
- Whatever looks like cheating becomes a report with the evidence, on the settings page and with `reports`. The host decides: nothing wrong, warn, send away, put the character back, or ban.
- `alerts name` lets a player hear of reports in the game and decide there with `/reports`.
- A banned player who comes back with a new account is recognized by many points together, none of which proves anything alone. The host gets a report with what is alike and decides.
- The button "Anti-Cheat Measures" at the login tells players before they log in what kinds of data a server collects, who sees them and for how long. It says openly that the details are left out.
- Game and server have to be updated together. See [cheating](docs/reference/anti-cheat.md).

## Unreleased — Join a server without a code

- The server code is gone. Whoever has a server's address makes an account and plays.
- A host can set a server password for new players, with `serverpassword` or on the settings page. The login page asks for it only then.
- The game remembers each server from the first visit and warns when another one answers at its address.
- New accounts are limited to 6 a day from one internet address and 50 in total.
- Server and players have to update together.
- See [ask for a password](docs/hosting.md#ask-for-a-password).

## Unreleased — Recovery that the host sets

- The host sets how fast players get health and mana back, in and out of combat, from 100 to 10000 percent: on the settings page or with `recovery`. The private world has the same in "World Settings" on the first screen, which was "Expansions".
- Mana comes back as fast standing as sitting. Sitting still brings health back faster.
- A creature's area spell near another player no longer stops the game's fight for a moment.
- Server and games have to be updated together. See [rest](docs/reference/combat-movement.md#rest).

## Unreleased — EverQuest's health and mana

- Your health and mana follow EverQuest's formulas. From level 50 on you have more of both: a level 50 warrior in medium gear goes from about 1,060 health to 1,920. New casters have much less mana and have to rest between fights. See [health and mana](docs/reference/balance.md#health-and-mana).

## Unreleased — Quests that could not be finished, and copies from recipes

- 292 recipes gave several full items with charges where EverQuest gives one, such as ten ten-dose potions instead of one. They earned up to 3,600 platinum a combine.
- 287 quest givers and 183 things on the ground of later expansions no longer appear before the host opens their expansion.
- 27 merchants who had no shop have one. 12 of 3,274 quest trades still want something without a source, 21 before.
- Handing in several equal scrolls where a quest wants different ones no longer loses them.
- See [quests](docs/reference/quests.md#copies-and-profit).

## Unreleased — How often creatures hit

- Creatures hit as often as in EverQuest. Those 10 to 20 levels below you hit about twice as often as before, those far below hardly ever. Your Defense skill, agility and Combat Agility now decide it, so casters are hit more than warriors. See [how often creatures hit](docs/reference/balance.md#how-often-creatures-hit).

## Unreleased — A server that runs for days

- The server no longer stands still for one to two seconds when the first players arrive, or for a quarter of a second when it first saves a zone.
- A file that cannot be written for a moment, because of a virus scanner or a backup, no longer stops the server's saves. A damaged zone file no longer keeps that zone from ever being saved again, and a character whose newest file is damaged comes back from the copy before it.
- Zones that you left are let go within seconds. Before, up to five of them stayed in memory, several hundred MB each.
- Nobody can log in any more while the server is stopping.
- The host can type `load` to see how busy the server is, and its log names every longer pause.
- New stress test with simulated players: `tools/dev/stress.py`, see [checks](docs/reference/online.md#checks).

## Unreleased — Test players and a hammer that stops them

- Test paladins and clerics no longer pick the Divine Hammer of Consternation, which makes its wearer invulnerable and unable to fight. A test paladin in the best gear of level 60 now does six times the damage.
- Every class was measured alone and in groups from level 1 to 65. See [class and fight balance](docs/reference/balance.md).

## Unreleased — High spells in the book, weather and night sounds

- The spell book lists spells, songs and abilities above level 50. Before, its level filter ended there and hid them.
- Weather set with `/weather` in one world no longer comes along to a server or back.
- Where a sound that never pauses by day gives way to calls at night, it now fades out, and the night is heard.

## Unreleased — No doubled items, no early expansions

- Trades, stalls, dropped things, corpses, quest hand-ins and shared coin come out exactly once on a server, also when a connection breaks, somebody changes zones or the server crashes in the middle. See [items and coins exist once](docs/reference/duplication.md).
- Spent charges stay spent when an item is sold and bought back, returned, or waits for room in the bags.
- Portal spells, item clicks, bind points, summoned corpses and wormholes no longer lead into a closed expansion. A server also refuses a changed game.
- On a server only players to whom the host types `debug name` can use the debug tools.
- A creature that died shortly before a server crash stays dead.
- Server and players have to update together.

## Unreleased — The game and the server always end

- An error while closing no longer keeps the game or the server open. The checks for player killing end by themselves again.

## Unreleased — Lying unconscious, and the danger of sitting down

- At 0 health you fall unconscious instead of dying. You are dead below -10. Until then a heal or a bandage saves you, and left alone you slowly recover.
- Creatures notice you from farther away while you sit, the undead and raid bosses from twice as far. Weak creatures that usually leave you alone attack too. In a fight a creature hates whoever sits a third more, until they stand.
- Players and server have to update together.
- See [unconscious](docs/reference/experience-and-death.md#unconscious) and [resting](docs/reference/combat-movement.md#rest).

## Unreleased — Spells on pets, and wormholes after a death

- A helpful spell on somebody's pet needs the pet in reach, not its owner. Before, a pet that fought far from its owner could not be healed by somebody beside it.
- Somebody else's wormhole no longer takes you along when you die just before it opens. You wake up at your bind point.

## Unreleased — Shielding, and alternate abilities that did nothing

- Warriors from level 30 can type `/shield` to take half of the blows meant for the targeted player.
- Living Shield, Permanent Illusion, Elemental Pact, Soul Abrasion, Unfailing Divinity and Dragon Punch now work. See [alternate advancement](docs/reference/alternate-advancement.md#rare-and-special-ones).
- Illusions end when you change zones or log out, unless you have Permanent Illusion.
- Shroud of Death and the other weapon blessings of shadow knights cast the right spell.
- Server and players have to update together.

## Unreleased — Hotbars and guards in debug mode

- Turning all abilities on or off keeps hotbars where you moved them, and at the size you gave them. Before, they jumped back.
- `/summonmob` lists city guards with the level they have in the open expansions.

## Unreleased — Raids of 72 and gear for later bosses

- A raid holds 72 in twelve groups. The raid window grows with it.
- `/summonraid large` brings 47 test players and `/summonraid full` 71. Without either word it is still 23.
- From level 51 test players wear gear of the open expansions, up to the Planes of Power, in medium and best. Up to level 50 they no longer get single pieces from later expansions.
- Against a boss that feels only weapons made against its kind, fighters in medium and best gear take such weapons.
- Players and server have to update together.
- See [test players](docs/reference/test-players.md).

## Unreleased — Guild wars

- Two guild leaders can put their guilds at war for 1 to 14 days with `/guildwar days guild`. Their members can then attack each other, whatever their level. `/guildpeace` from both ends it early. See [player killing](docs/reference/player-killing.md).
- The guild window shows whom you are at war with.
- Server and players have to update together.

## Unreleased — Strikes beside a spell

- A bash, kick or taunt while you cast hits your current target, and the spell still goes to the one it was meant for. Before, a heal on a friend could end up on nobody.
- A blow on its way ends with the attack. Before, it could land on a creature you had already left.
- Area spells from items no longer go through walls.

## Unreleased — Strong buffs need a level

- Buffs learned after level 50 only take hold of friends who are high enough, such as level 45 for Aegolism. Group buffs still reach everyone. See [class spells](docs/reference/class-spells.md#rules).

## Unreleased — Volumes, brightness, chat text size, target keys and a help window

- Music and combat have their own volumes under Escape, Settings, Audio. Music starts as loud as Environment was.
- Brightness and Chat Text Size are under Graphics.
- F2 to F6 target the others in your group, F7 the nearest player, F10 the nearest merchant, guard or other villager, and T goes back to your last target. All can be changed under Controls.
- F11, `/help` or Escape, Help opens a window with the first steps, all keys and all chat commands.
- See [keys and views](docs/reference/controls.md#targets).

## Unreleased — Creatures' area spells hit everyone

- Blasts, roars and rains of creatures hit every player, test player and pet in reach, not only the one they fight. Walls protect against most of them.
- Test players who are hit that way join the fight.
- Server and players have to update together.

## Unreleased — Dragons that pick their fights, bosses that fear one weapon

- Lord Nagafen and Lady Vox send away everyone above level 52 once Kunark is open, also those who fight them from outside the lair.
- Emperor Ssraeshza, Lord Inquisitor Seru and other bosses of the later expansions feel only weapons made against their kind. Spells work as before.
- On a server, quest creatures that wait for visitors now meet each player who comes, not only the nearest one.
- See [raid bosses](docs/reference/raid-bosses.md#rules) and [creature classes](docs/reference/mob-classes.md).

## Unreleased — Chat channels and item links

- `/join name` opens a chat channel or enters one, across all zones and with a password if you like. `/1 hello` talks there. `/list`, `/leave 1` and `/chat` do the rest.
- Alt-click an item in any window to link it in chat. Point at a link to read about the item.
- A tell plays two soft notes. `/tellsound off` ends that.
- `/hidecorpses all`, `allbutgroup`, `looted` or `none` chooses which corpses you see.
- Server and players have to update together. See [social](docs/reference/social.md).

## Unreleased — Players change their own password

- On a server, **Change Password** stands above the list of your characters. It asks for the old password.
- Server and players have to update together.

## Unreleased — Sleep, roots and walls

- Any damage wakes a sleeping creature. Leave the ones your enchanter has put to sleep alone.
- Spells that hurt can break roots, and rooted creatures sometimes get free by themselves. A rooted creature hits whoever is closest.
- Harmful spells no longer go through walls. "You cannot see your target" means that something is in the way.
- Enhanced Root and Viscid Roots work.
- Players and server have to update together. See [class spells](docs/reference/class-spells.md#rules).

## Unreleased — Apply Poison

- The skill Apply Poison decides how often a rogue gets a poison onto the blade, and grows with use. A failure wastes the vial. With Poison Mastery it never fails.
- It needs level 18, a lesson from the guild master and a piercing weapon in the main hand. The first blow that hurts now delivers the poison, instead of a random later one.

## Unreleased — Invisible players are invisible

- On a server, invisible and hidden players can only be seen by those who see the invisible, with the name in parentheses. Your own group is no exception, but the group window still targets them.
- Invisibility sends your pet away and breaks a charm, as in EverQuest. The Hide skill does not.
- Server and players have to update together.

## Unreleased — Bags have sizes

- A bag holds only things up to its size, as in EverQuest: a belt pouch takes small items, a backpack also swords and shields. The tooltip shows the size of an item and what a bag holds.
- What already lies in a bag that is too small stays there and can be taken out. Loot and purchases go to the next bag that is large enough.

## Unreleased — Fifteen buffs, rains and bane weapons

- You can be under fifteen spells and songs at once, good and bad together, as in EverQuest. When they are all taken, a new buff does not take hold, and a harmful spell pushes out your first buff.
- Rain spells of creatures, and those from items, strike the same spot three times. Walk away to escape the rest.
- Bane weapons work against every race they are made for, also grimlings, shissar, sonic wolves and the others of the later expansions.
- Focus items that extend the range of spells work.
- Travel spells for the group take your test players along, also on a server. Players and server have to update together.
- See [class spells](docs/reference/class-spells.md#rules), [items](docs/reference/item-catalog.md#rules) and [test players](docs/reference/test-players.md).

## Unreleased — Small boats to steer

- 30 small boats lie in the Ocean of Tears, Lake Rathetear, the Oasis of Marr, Qeynos Hills, Toxxulia Forest, Dagnor's Cauldron and Erud's Crossing. Click one or press U to get in, then right-click it or press U to take control. The movement keys steer it, and others can ride along, also on a server.
- See [ships and ferries](docs/reference/boats.md#small-boats-to-steer-yourself). Game and server have to be updated together.

## Unreleased — A rare crash while entering a zone

- The game no longer closes by itself now and then on a loading screen, while the character window and the hotbars are prepared.
- The same kind of crash is gone for games without a graphics card, which is how the tests run. A server could have had it too.

## Unreleased — Creatures that change, and a war that Thurgadin can lose

- Quest scripts now change a creature's race, color and size: Quarm loses his heads, Maareq the Prophet grows into a monster, and the islanders of the Plane of Sky have their right shapes.
- 982 people and creatures in 83 zones sit, kneel or lie where EverQuest has them do so, instead of standing.
- When the last Coldain ring war is lost, Thurgadin and Icewell Keep lie dead for two hours.
- Earth elementals walk on land. The game took them for eels.
- Players and server have to update together.
- See [quests](docs/reference/quests.md#events-that-reach-another-zone).

## Unreleased — More rules for player killing

- Pets of players you can attack can be attacked too, and they defend themselves and their owner.
- Nobody camps out of a fight with another player. Whoever quits in one leaves a body behind for a minute, and it can be killed.
- Hosts can switch on teams by race or deity (`killing teams race`, `killing teams deity`) and let the killer take one item (`killing items on`). Both are off by default.
- See [player killing](docs/reference/player-killing.md).

## Unreleased — See where others' spells land

- On a server, the spells of other players, their pets and their test players show their effect on whoever they hit or help. A creature's spell now shows on its target instead of on the creature that cast it.
- A creature that another player has charmed shows its casting effects.
- A spell you cast on a friend shows on them alone, no longer on you as well. Healing another player shows on them too.
- Server and players have to update together.

## Unreleased — Lightstones shine

- Lightstones, lanterns, fire beetle eyes and some 600 items in all light up what is around you, by EverQuest's rules: what you wear shines, a few also from the pack, and only the strongest counts. On a server the others see your light too.
- Players and server have to update together.
- The lamps, torches and braziers missing from Luclin and the Planes of Power are back, 7,345 objects in 53 zones, and they burn. Files prepared before 2026-12-28 have to be extracted again for that.
- See [fire and light](docs/reference/fire.md#carried-light).

## Unreleased — Weapons for charmed creatures

- A charmed creature takes weapons and other items, like any pet. It keeps them when the charm breaks, and leaves them on its corpse. If it dies while charmed, they are gone.
- Server and players have to update together.
- See [pets](docs/reference/pets.md#charm).

## Unreleased — Beastlords fight as beastlords

- The 30 beastlords among the creatures and guild masters no longer fight as shamans. They punch with both fists, kick, block and riposte, and cast beastlord spells.
- Three of them, such as Gesha Mraal in Grieg's End, call a warder that fights beside them.
- See [creature classes](docs/reference/mob-classes.md#how-they-fight).

## Unreleased — More chat commands

- `/afk`, `/lfg`, `/anonymous`, `/roleplay`, `/surname` (from level 20, once), `/played`, `/yell` for help nearby, and `/general` for the whole zone.
- `/who lfg` lists everybody who is looking for a group, and `/who 10 20` everybody of those levels.
- See [social](docs/reference/social.md).

## Unreleased — Invented abilities gone

- Defensive Stance and Poison Blade are removed, because EverQuest never had them. Characters who knew them lose them, and their hotbar slots become free.
- /consider tells a creature's level, but no longer its health.

## Unreleased — Compact tooltips that compare gear

- Items, spells, songs, abilities and buffs share one smaller tooltip, and it says the same on the hotbar, in the spell book, at merchants and everywhere else. Item effects and scrolls also tell what their spell does.
- Beside an item is what would change against the gear you wear in that place: + for more, − for less, green for better, red for worse. Rings, ears and wrists compare with both, two-handed weapons with both hands.
- See [tooltips](docs/reference/tooltips.md).

## Unreleased — No more doubled banners

- The green banners in Crushbone no longer flicker with red ones. In 84 classic and Kunark zones 3,822 objects had a second, wrong one in the same spot. They are gone, and nobody bumps into them anymore.
- Each zone is prepared again the first time you enter it, which makes that one loading screen longer.
- See [the extractor](docs/reference/eq-extractor.md#objects-placed-twice).

## Unreleased — Cooldowns on the hotbar

- What has to wait on a hotbar is dark, and lights up from the bottom to the top with a hard edge until it can be used again. Small digits in the top left corner tell the minutes and seconds.
- See [cooldowns](docs/reference/controls.md#cooldowns-on-the-hotbar).

## Unreleased — Loot window by item

- The loot window shows each item once, with how many there are, instead of one corpse after the other. A click takes them all, Ctrl-click asks how many.
- With the mouse on an item, a list beside the window shows which creatures dropped it. A click on a name lights up that corpse in the world for a minute.
- Right-click a corpse to open the loot window again.
- Auto-loot, auto-sell and auto-destroy now apply at once to everything of that item in the loot window, and not only to future drops.

## Unreleased — Ladders can be climbed

- Walk or swim into a ladder and keep going to climb it, move back to climb down, and jump to let go. At the top you step off by yourself. This works for all 118 upright ladders in 30 zones, among them the ones out of Crushbone's moat.
- Other players on a server see you climb.
- Pets and creatures with hands follow you up. `Climbers.json` lists who climbs.
- See [ladders](docs/reference/ladders.md).

## Unreleased — No more stripes on the ground

- Open ground no longer shows faint, evenly spaced stripes under the sun or moon. They were the ground's own shadow on itself, in every outdoor zone.

## Unreleased — Epic weapons come alive

- Every class's epic weapon has a volumetric effect of its own, none of it from pictures. The Singing Short Sword drips musical notes, Innoruuk's Curse gives off ghostly skulls, the Nature Walker's Scimitar sheds leaves, and so on.
- A swing leaves notes, leaves and sparks behind in the air. The weapons light what is around them.
- Everybody sees them: on you, on the character sheet, and on other players.
- Other players' torches and burning weapons show their flames, which were missing.
- See [epic weapons](docs/reference/epic-weapons.md).

## Unreleased — Windows close when you walk away

- Conversations, shops, banks and guild master lessons close by themselves once you are 15 m from the one you are dealing with, up and down included. What you carry on the pointer goes back to its place.

## Unreleased — EverQuest's own size, and higher jumps

- Everybody is 13.6% bigger, players and creatures alike, which is their true size against EverQuest's walls and doors. A human man now stands 2.45 m tall, and the camera sits a little higher.
- You jump 1.6 m instead of 1.2 m, as high as in EverQuest, and get onto a ledge up to about 2.2 m if you keep moving into it. The wall below Trainer Hill in Crushbone is one of them.
- See [model sizes](docs/reference/model-sizes.md) and [jumping](docs/reference/combat-movement.md#jumping).

## Unreleased — Combat numbers stay with windows open

- Numbers over heads no longer disappear while the character sheet or the spell book is open.

## Unreleased — See how far a spell around you reaches

- Spells, songs and abilities that strike everything around their caster send out a ring of glowing motes. It flows over the ground and has faded out where the reach ends.
- Songs show it in full once, then faintly each time they repeat. Creatures, test players and other players on a server show it too.
- Server and players have to update together.

## Unreleased — Numbers on stacks

- Stacked items show how many there are in their bottom right corner, white on a dark see-through background: in the inventory, bags, bank, trades, worn gear, hotbars, merchants, the Bazaar and on the pointer. One alone shows no number.

## Unreleased — Colors instead of labels on combat numbers

- Each kind of number over a head has its own color, and DoT, HoT and Pet are no longer written behind it. "Labels on combat numbers" in Options, Gameplay brings them back, in capitals.
- Words such as MISS and DODGE always show, in capitals too.

## Unreleased — Quieter Melody

- Melody plays each song aloud once and then goes on silently, until you stop and start it again. "Hear each Melody song only once" in the audio options switches that off.

## Unreleased — Weapons face forward

- The skull on a staff, the edge of an axe and the blade of a scythe look forward instead of back, in both hands, on players, creatures and corpses. This was wrong for the models without bones. The others stay as they were.
- Claws point forward out of the fist instead of straight up.
- See [held items](docs/reference/equipment-looks.md#held-items).

## Unreleased — Stronger pets are bigger

- The higher the level of a summoned pet, the bigger it is: as tall as a gnome at level 1, as a high elf at level 60. Charmed creatures keep their size.

## Unreleased — Combat numbers move fluidly

- Numbers and words over heads are tossed up on a soft spring: they swell, swing a little past their place, settle and slip away, instead of rising at one speed.
- When hits come fast, older numbers glide up out of the way of new ones.
- See [combat](docs/reference/combat-movement.md#numbers-over-heads).

## Unreleased — Casting effects last as long as the spell

- The effects of a spell or song keep playing until it is cast or interrupted, instead of once at the start. They follow the caster.
- It is the same for the player, creatures, pets and test players. On a server, other players and their pets show their casting effects too, which were missing.
- Server and players have to update together.

## Unreleased — See-through pictures

- The ropes over Crushbone's cooking pots no longer stand on an orange sheet. The same fault is mended on ladders, chains, rugs, flags, chairs and bones in other zones.
- See [pictures that lost their transparency](docs/reference/cutout-textures.md).

## Unreleased — Cast bar that moves

- The cast bar has the name of the spell or song over it. Drag it anywhere, and pull its edges or corners to any width and height.
- It starts higher than before, clear of the hotbars. It shows only while you cast, so the interface editor (K) shows it at any time to place it.
- Songs that Melody plays no longer use it. A song you start yourself does.
- Only Bards have Melody, also while debug mode allows every ability. The slots no longer cover Weight, Food and Drink on the character sheet.

## Unreleased — Waypoints on the map

- Right-click the full map and choose "Set Waypoint". The wisp leads you there, with a pin and a line on both maps and a dot on the compass. Every class can do it.
- Click the name of a neighbouring zone on the map to be led to its zone line.
- Right-click the waypoint to clear it, on either map. It also goes when you reach it or leave the zone.
- It works the same on a server, and only you see it. See [waypoints](docs/reference/tracking.md#waypoints).

## Unreleased — Checks leave the player's files alone

- Every check plays in an empty folder of its own: characters, worlds, settings, window places, icon choices and logs. Until now, checks could change `settings.cfg` and wrote into the logs of a running game.
- Where somebody plays, a check without a log of its own (`--log-file`) refuses to start.
- Someone in the shape of a wolf, bear, imp or the like no longer shows robes and staffs.

## Unreleased — See what your pet carries

- P, or Items in the pet window, shows the eight things your pet can carry. Drop an item there to give it away for good.
- A pet no longer takes a bag, which used to lose what was in it.
- See [pets](docs/reference/pets.md#in-a-fight).

## Unreleased — Drop and delete items

- Pick up an item and click the ground, or drag it out of the window, to drop it. Anybody can pick it up, and after 30 minutes it is gone.
- Options, Gameplay has a switch for the question before dropping.
- The character window has a Delete button, which also takes No Drop items. It always asks.
- Server and players have to update together.
- See [items on the ground](docs/reference/ground-items.md).

## Unreleased — Creatures ride lifts

- On the lifts of Kelethin and Mistmoore, creatures and guards that find no other way call the lift and ride it after you, or on their way home.
- See [doors](docs/reference/doors.md#where-the-game-differs-or-guesses).

## Unreleased — Quests can be finished

- Drops and creatures that quests need, and that came to a zone with a later expansion, now appear when the host opens that expansion. With everything open, 21 of 3,266 trades still lack an item, instead of 343.
- See [quests](docs/reference/quests.md#what-quests-need).

## Unreleased — More shields and shapes are seen

- Shields that also fit the back, such as the Shield of the Pack Slayer, are drawn in the hand, count as shields for Bash, and go to the hand first.
- Spells that turn someone into a wolf, werewolf, bear, froglok, imp, scarecrow or spectre change the body. Before, only the buff showed.

## Unreleased — Scripted battles play out

- The Coldain ring wars and the battles of the Wakening Land, Hollowshade Moor, Grimling Forest and Jaggedpine now run to their end, won or lost, alone and on a server.
- Creatures help hurt friends against other creatures, cast at each other, and turn to the next enemy when one falls.
- Something that other creatures or guards killed is worth nothing, unless players did half of the work.
- See [quests](docs/reference/quests.md#scripted-battles).

## Unreleased — Creatures find their way

- Creatures walk around walls, trees and fences, through doorways, up stairs and over bridges, instead of pushing against them and then walking through. This goes for chases, guards, the walk home, patrols and test players, in every zone.
- Patrols keep to EverQuest's routes and leave them only where a route leads through something solid.
- The game and the server no longer freeze for a quarter second now and then, mostly just after entering a zone.
- It works the same on a server. Zones need no new files. See [pathfinding](docs/reference/pathfinding.md).

## Unreleased — Ships that sail

- The 18 ships of EverQuest through Planes of Power sail their routes on a timetable. Walk aboard by the gangplank, click the ship or press U, ride on deck into the next zone, and press U at a pier to step ashore.
- `/boats` lists the ships of a zone and when they come.
- Players on a server see each other on the same deck.
- Server and players have to update together.
- See [ships and ferries](docs/reference/boats.md).

## Unreleased — Books and notes

- Right-click a book, note or letter to read it, or put it on a hotbar. 87 of the 788 have no known text.
- See [books](docs/reference/books.md).

## Unreleased — Reconnecting, bans and several raids

- When the connection to a server breaks off, the game finds its way back by itself. You are where you were, and your group and raid have waited.
- The server list shows how many are playing, or that a server is offline.
- The host can ban players (`ban`, `unban`, `bans`).
- Several raids can run on one server at the same time.
- Server and players have to update together.
- See [online play](docs/reference/online.md#when-the-connection-breaks-off).

## Unreleased — The layout holds on every screen

- Windows keep their places at the edges and to each other when the game moves to another screen.
- Each shape of screen has its own layout, so moving windows on a laptop leaves the one of the wide monitor alone.
- The interface editor (K) no longer pins the hotbars to the size of the screen, or shrinks frames each time it opens.
- See [window layout](docs/reference/window-layout.md).

## Unreleased — Creatures heal, gate and hide

- A creature that fights nobody heals by itself, all of its health in about two minutes. Townspeople do too.
- With Kunark open, casters gate away at 20% of their health, and come back a little stronger. Stun or interrupt them.
- Some creatures, such as certain air elementals, are invisible while they rest. Who sees the invisible sees them.
- Bard creatures stay without songs, as in EverQuest.
- Server and players have to update together.
- See [mob classes](docs/reference/mob-classes.md#how-they-fight).

## Unreleased — Player killing

- Give the Tome of Order and Discord to a Priest of Discord, and others who did the same can attack you, and you them. Nothing changes for anybody else.
- The killer takes the coin. Belongings stay on the corpse, and no experience is owed.
- The host can switch it off or open it to everyone, on the settings page or with `killing off`, `killing choice` and `killing everyone`.
- `/pvp` tells the rule. Server and players have to update together.
- See [player killing](docs/reference/player-killing.md).

## Unreleased — Turn radius

- Escape, Controls has a Turn Radius slider from 1 (almost spinning on the spot) to 100 (a huge circle). It starts at 11, a quarter of the old circle, so the turn keys turn four times as fast as before. 31 is the old turning.
- `/turnradius 20` does the same in chat, or in a macro on a hotbar.
- See [keys and views](docs/reference/controls.md#turn-radius).

## Unreleased — Experience bar in its own window

- The experience bar left the character sheet. Drag it anywhere, and pull its edges or corners to any width and height.
- Debt is the red part after your progress. While you put experience into advancement points, a second bar shows the next point.
- Point at it for the exact numbers.

## Unreleased — Every item click works

- The last items whose spell did nothing work: Identify, resurrection, Bind Affinity, Translocate, Concussion, Screech Immunity and the Arx Key.
- Pet spells from items, such as Burnout, reach the pet. They landed on the player.
- Cry of Fire, Pestilence Shock and Soul Claw from items set off their second spell in a fight.
- Server and players have to update together.
- See [item effects](docs/reference/item-effects.md#special-effects).

## Unreleased — Armor on every body

- Bodies that the game had saved before December 21, 2026, at 21:21 Eastern, such as the human male, did not show armor. The game makes them anew when it first needs them.
- Summoning test players without ground nearby no longer uses up their places on a server.

## Unreleased — Items on hotbars

- Drag a usable item or a bag to a hotbar, or pick it up and click a slot. It stays in its place, and the slot shows how many or how many charges are left.
- See [item effects](docs/reference/item-effects.md#hotbars).

## Unreleased — Pets with bodies and orders

- Pets walk beside you, run to their foe, are struck and die. Creatures go for the pet or for you, whichever they hate more.
- A pet window with a button for every order, and `/pet` in chat and macros. The buttons can be dragged to a hotbar.
- Damage to your pet and misses against it show over its head.
- New spells: Summon Companion, Tiny Companion, Valiant Companion, Sight Graft, Voice Graft, Rage of Zomm and Dyzil's Deafening Decoy.
- Servants such as the swords of Call of Xuzl, and the familiars of wizards, have bodies.
- You cannot have more than one pet at a time. Send the old one away first.
- Charmed creatures fight for you, and turn on you when the charm breaks.
- Click a pet with an item to give it a weapon. Helpful spells reach pets, also those of friends.
- Everybody on a server sees all pets move and fight. Server and players have to update together.
- See [pets](docs/reference/pets.md).

## Unreleased — Night vision and missing visuals

- Races see differently in the dark. Dark elves see best, with a purple tint. Most others have infravision, slightly red. Humans, barbarians and erudites see the night as it was. Spells, items and illusions give sight too.
- Townspeople and creatures wear their robes and colors, and hold their weapons and shields. A corpse keeps them.
- Items on the ground have their own models.
- Lamps without a flame shine.
- Buttons click.
- The 18 skills without an icon have one, and so do Slam, Intimidation, Dragon Punch, Ranged Attack, resurrection, Bind Affinity and 50 travel spells.

## Unreleased — Merchants keep what you sell

- What you sell to a merchant stands on their shelf until somebody buys it. On a server everyone shares the shelves.
- A few goods run out, such as 20 peridots at one jeweller, and come back after 72 minutes.
- Server and players have to update together.
- See [merchants](docs/reference/merchants.md#shelves).

## Unreleased — Following, sharing, emotes and friends

- Num Lock runs on by itself. `/follow` follows another player or a test player.
- `/split` shares coin with your group. `/inspect` shows what somebody wears.
- About 85 emotes such as `/wave` and `/bow`, with a gesture where EverQuest had one.
- O opens a list of friends with where they are, and of players you ignore. Both are saved with the character.
- Server and players have to update together.
- See [social](docs/reference/social.md).

## Unreleased — Player traders in the Bazaar

- On a server, players sell from trader's satchels in the Bazaar: `/trader` sets the prices and opens the stall, `/bazaar` searches what everyone sells.
- Right-click a trader to see their goods. A step ends the stall.
- Server and players have to update together.
- See [the Bazaar](docs/reference/bazaar.md).

## Unreleased — Reagents

- Spells use up their components: bone chips, malachite, peridots, bat wings and so on. Merchants sell most of them.
- The tooltips on the hotbar and in the spell book say what a spell needs.
- A fizzle or a broken cast costs nothing. Test players need none.
- See [item rules](docs/reference/item-rules.md#reagents).

## Unreleased — Creatures find their way

- Creatures walk around walls, trees and fences, through doorways, up stairs and over bridges, instead of pushing against them and then walking through. This goes for chases, guards, the walk home, patrols and test players, in every zone.
- Patrols keep to EverQuest's routes and leave them only where a route leads through something solid.
- It works the same on a server. Zones need no new files. See [pathfinding](docs/reference/pathfinding.md).

## Unreleased — Test players on a server

- `/bot`, `/summongroup` and `/summonraid` work on a server. Others see your test players, fight beside them, can heal them and invite them.
- Loot from creatures that only test players fought goes to whoever summoned them.
- Server and players have to update together.
- See [online play](docs/reference/online.md#test-players).

## Unreleased — Mounts

- Bridles from the stable hands in the Bazaar call a horse, in four colors and five speeds. Paladins and shadow knights can call their own.
- A mount runs at its own speed, outdoors only. A rider who stands still rests as if sitting. Click the effect to get off.
- Other players see you ride. Server and players have to update together.
- See [mounts](docs/reference/mounts.md).

## Unreleased — Item rules

- You can own only one of a Lore item, counting what you wear, carry and have in the bank.
- No Rent items are gone after you have been away for 30 minutes.
- Race and deity limits count. What you wear already stays on until you take it off.
- Beastlords, Iksar and Vah Shir can wear the items that EverQuest gives them. About 2,150 were missing for Beastlords.
- New characters start in clothes of their own size.
- See [item rules](docs/reference/item-rules.md).

## Unreleased — Quicker landing from a fall

- The falling pose fades out in 0.12 s after touching down, instead of 0.25 s. Landing from a jump is unchanged.
- Landing on a slope while walking no longer starts a stride of the run first.

## Unreleased — The Plane of Time

- The sundials work. They lead a raid of seven or more through the five trials, the gods and Quarm, with EverQuest's own scripts.
- On a server, scripts that mean everyone in the zone now reach everyone, not only one player.
- Creatures walk the routes that their scripts lay out, and timers that a script sets on another creature run.
- See [the Plane of Time](docs/reference/plane-of-time.md).

## Unreleased — Guild window

- **G** opens your guild: members, ranks, events and history. The key can be changed under Escape, Controls.
- Ranks have names and permissions of the guild's own. The server checks them for every button and command.
- A calendar holds the guild's events, once or every week. Members answer whether they come, and get a reminder.
- Members have notes, and officers have notes of their own.
- `/guild` opens the window now. `/guildlist` lists the members in the chat.
- Server and players have to update together. Older guilds keep their members, officers and leader.
- See [online play](docs/reference/online.md).

## Unreleased — Bosses of the later zones

- Almost 7,000 creatures have their EverQuest lines: battle cries, last words, taunts over a slain player.
- Bosses use more of their abilities. Great dragons shrug off spells cast from afar, some cannot be taunted, some run at low health, and slowing Magmaton makes him faster.
- Scripts notice when a creature kills a player. The ring in the Temple of Veeshan and the Sleeper depend on it.
- Server and players have to update together.
- See [creatures](docs/reference/mob-classes.md#how-they-fight).

## Unreleased — Alternate abilities in melee

- Combat Fury, Finishing Blow, Double Riposte, Return Kick, Flurry, Ambidexterity, Archery Mastery, Headshot, Slay Undead, Chaotic Stab, 2 Hand Bash, Technique of Master Wu and the others for fighters now work. So do those for Harm Touch, Lay on Hands, Mend and Feign Death.
- Warriors and monks sometimes strike three times from level 60.
- See [alternate advancement](docs/reference/alternate-advancement.md#melee).

## Unreleased — Pets of other players

- On a server you see the pets of others. They walk beside their owner, fight at their side, and can be targeted. Your own pet still has no body.
- Game and server have to be updated together.
- See [online play](docs/reference/online.md).

## Unreleased — Flags for the Planes of Power

- Portals to the higher planes ask for the flag or level that EverQuest asked for. `/flags` shows what is open and what is missing. In Debug Mode `/flags all` gives every flag.
- Quest creatures now notice what you carry. Until now a script that asked whether you had an item always heard no.
- 190 creatures ran the script of a namesake and now run their own.
- Server and players have to update together.
- See [planar flags](docs/reference/planar-flags.md).

## Unreleased — Melee, bows and disciplines

- You dodge, parry, block and riposte attacks from the front, as far as your class and level know how.
- Kick, Bash, Backstab and the monk strikes grow with skill and level. New: Slam, Dragon Punch, Intimidation and critical hits. All strikes share one timer.
- Ranger Kick now comes at level 5, Backstab at 10 and Flying Kick at 30. Harm Touch, Lay on Hands and Mend have EverQuest's strength. The first two can be used every 72 minutes.
- Ranged Attack shoots your bow or throws the weapon in your ranged slot, at least 8 meters away. It uses up arrows, and refills them from your bags.
- With Kunark open, the fighting classes learn disciplines, most of them from level 51.
- See [melee](docs/reference/melee.md).

## Unreleased — Call of the Hero, Summon Corpse and other spells of travel and sight

- New for every class that had them: Call of the Hero, Evacuate and Succor, Translocate, Summon Corpse, Sacrifice, Shrink and Grow, Bind Sight, Eye of Zomm, Sentinel, True North, the spells that sense undead, summoned creatures and animals, and Wake of Karana.
- They work between players on a server. Translocate and Sacrifice ask first.
- Server and players have to update together.
- See [class spells](docs/reference/class-spells.md#spells-that-move-or-change-someone-in-the-world).

## Unreleased — Alternate advancement

- From level 51 a share of your experience can go to points instead of the next level, once Luclin is open. The points buy 210 abilities of EverQuest, from more strength to Divine Arbitration. Planes of Power adds its own.
- N or /aa opens the window. In Debug Mode it also hands out points.
- Attributes stop at 255, unless Planar Power raises that.
- See [alternate advancement](docs/reference/alternate-advancement.md).

## Unreleased — Corpses of players show their gear

- Your corpse wears and holds what you died in: armor, helmet, robe, weapon and shield. What you take back no longer shows. Corpses that lie there already are dressed too.
- On a server everyone sees it. Game and server have to be updated together.

## Unreleased — Spells that do more than damage

- New for every class that had them: Banishment and Disintegrate, Remove Curse, Death Pact and Divine Intervention, Spellshield and Manasink, the voices and visages that change how much creatures mind you, focus spells such as Blessing of Faith, Hawk Eye, Amplification, Invisibility versus Animals, Splurt, Defoliate, Convergence and others.
- Night vision brightens the dark, and absorbing spell damage works.
- Concussion and Cinder Jolt now really lower a creature's anger.
- Server and players have to update together.
- See [class spells](docs/reference/class-spells.md).

## Unreleased — Banks, weight, food, falls and drowning

- Right-click or hail a banker to open your bank: eight places, your coins, and two places shared by your characters once Luclin is open. There are 56 bankers from Qeynos to the Plane of Knowledge. See [bank](docs/reference/bank.md).
- Items and coins have weight. Your strength is the limit in pounds, and more makes you slower and less agile. Ten coins weigh a pound, so carry a fortune to the bank. Monks have more armor class with a light load.
- You eat and drink from your bags by yourself, or by right-click. After hours without, mana and endurance stop returning. New characters start with bread and milk.
- Falls from more than 5 m hurt, and long dives drown. Safe Fall, Swimming and Enduring Breath now matter. Alcohol makes you strong, dull and unsteady.
- The character sheet shows weight, food and drink. See [falls, breath, weight and food](docs/reference/survival.md).
- Game and server have to be updated together.

## Unreleased — City guards can be fought

- Guards of every city can be attacked with one press or any spell, and give experience, loot and faction changes. Their friends help them.
- While only the classic game is open, guards at the gates have their strength of early 2000. From Kunark on they are level 50 with about 32,000 hit points, as after the patch of May 2000.
- 571 more people are now guards, such as the bashers of Grobb, the bouncers of Oggok, the troopers of Cabilis and the clockworks of Ak'Anon.
- See [guards](docs/reference/guards.md).

## Unreleased — Guilds, duels, and what others wear

- Players on a server can found a guild with `/guildcreate`, invite others, make officers, and set a message of the day. The guild shows under the name and in `/who`, and `/gu` reaches it in every zone.
- Other players show with their armor, weapons, face and illusion instead of a plain body.
- Players can duel: `/duel` or the menu of the target frame. The loser is left with one point of health and loses nothing.
- Server and players have to update together.
- See [guilds](docs/reference/online.md#guilds) and [duels](docs/reference/online.md#duels).

## Unreleased — Torchlight and the sounds of each zone

- Torches, campfires and braziers light what is around them, and so does a torch in somebody's hand. By day it hardly shows.
- Sun and moon light every zone from the right side now. Until now most walls and hills had their light from a wrong direction, so the ground was dull and trees threw no shadows on it.
- Every zone has EverQuest's own sounds: birds by day, crickets by night, brooks, taverns, caves. Outdoors the wind blows, more in bad weather, and fires crackle close by. "Environment Volume" sets how loud all of that is.
- See [fire](docs/reference/fire.md) and [sounds of a zone](docs/reference/ambience.md).

## Unreleased — EverQuest's own numbers for every spell

- The last 118 invented spells and songs, most of them up to level 20, are gone. The real ones took their place, with their own levels, mana, cast times and strengths. A character keeps what it learned.
- Every spell has its own range instead of 40 m. Most harmful spells reach 61 m and most helpful ones 30 m.
- Eight spells that were missing by mistake are in, such as Cannibalize II, Concussion and Scale of Wolf.
- Sleep has its real level limit, stuns end at level 55 creatures and fear at 52.
- See [class spells](docs/reference/class-spells.md).

## Unreleased — Deleting a character

- Character select has Delete Character at the lower right. It asks you to type the character's name first, because a deleted character cannot be brought back. It works for your own world and on a server, where the name becomes free again.
- Game and server have to be updated together.

## Unreleased — Choose your keys, and first-person view

- Every key can be changed under Escape, Controls, also to combinations such as Ctrl+E and to extra mouse buttons. Strafing left and right have actions of their own now, without a key at first.
- F9, or zooming in all the way, looks through your character's own eyes.
- See [keys and views](docs/reference/controls.md).

## Unreleased — The dead keep their armor and color

- Creatures no longer change their look when they die. People lost their armor, and black and polar bears turned brown. Every armor, color and head of all zones now stays, also for other players on a server.
- Corpses from older saves take the look of a creature with the same name in the zone. Where there is none, they stay plain.

## Unreleased — Iksar, Vah Shir, beastlords and level 65

- Opening Kunark lets players begin as Iksar in Cabilis and raises the highest level to 60. Luclin brings the Vah Shir of Shar Vahl and the Beastlord. Planes of Power goes on to level 65.
- All classes have their spells, songs and skills up to level 65, each with the expansion it came with. That more than doubles the number of spells.
- Clerics and paladins have their other resurrection spells. Shadow knights have their spells that make a creature furious.
- Merchants, recipes and quests follow the open expansions too.
- Characters stay as they are when an expansion is closed again.
- See [expansions](docs/reference/expansions.md).

## Unreleased — No freeze at a kill

- A kill no longer stops the game when a lot of loot is unclaimed. The loot window built a row for every waiting item, twice at each kill: 1.3 seconds with 276 corpses. It now builds only the rows in view, which leaves about 4 ms.

## Unreleased — The host opens the expansions

- A server has a settings page with a checkbox for each expansion. Type `settings` in the server window. The private world has the same under "Expansions" on the first screen.
- An open expansion can be reached the way it was in EverQuest: ships to Kunark and Velious, the spires to the Nexus on Luclin, and the books of the Plane of Knowledge. Druids and wizards get its portal spells.
- Changes work at once, also while people play. Game and server have to be updated together.
- See [expansions](docs/reference/expansions.md).

## Unreleased — One setup file, and one folder for the game's files

- The first launch asks which folder everything is read from: zones, creatures, animations, textures, icons, sounds and music. It takes an EverQuest installation, several side by side, or files that are ready, and says what it found and what is missing. Computers that already play are not asked.
- **Game Files** on the first screen changes the folder later, and can check every file against a list.
- `package.cmd` makes one setup file with the game and the server, which needs no other program. It can carry a server's address and code.
- The server can open its port on the router (`internet on`) and keep a DuckDNS name up to date (`duckdns`).
- **Host a server** is one script. It asks four questions the first time and does the rest: firewall, zones, router, starting with Windows, staying awake, daily backups, and starting again after a crash or an update.
- Spell effects are read from the EverQuest installation like everything else.
- See [host a server and play together](docs/hosting.md) and [packaging](docs/reference/packaging.md).

## Unreleased — Teleport through a wormhole

- Teleports no longer show a loading screen. A wormhole opens in front of you while you cast, and the zone you are going to comes into focus in it as it loads. Then it draws you in and opens out around you.
- This covers druid and wizard travel, Gate, evacuations, items, and clicked stones and portals. Teleports inside a zone take a short version.
- Online, group travel spells take the real players in your group along. All of them see the wormhole.
- If the cast is interrupted, the wormhole shrinks away and you stay where you are, in control all the time.
- A zone's music no longer holds the game up when it starts.
- See [wormholes](docs/reference/wormhole.md).

## Unreleased — Filth in the Plane of Disease

- The "water" of the Plane of Disease is thick, diseased sludge instead of a painted picture: a wrinkled skin of scum, clots, oily patches, bubbles that swell and burst, and froth along the banks.
- Under it the view is murky, with shreds floating by, but you can still see your character. Coming up, muck runs down the view for two seconds.
- It sticks to whoever was in it, drips off, dries, and takes about a minute and a half to come off on land. Clean water washes it off in seconds.
- The same sludge in the Crypt of Decay, the Planes of Innovation, Torment, Tranquility and Time looks like it too, in brown. Nothing about swimming or damage has changed.

## Unreleased — Kunark, Velious, Luclin and the Planes of Power are inhabited

- 97 zones of the four later expansions have their creatures, townspeople, guards, merchants and raid bosses, with their timers, routes, levels, spells, loot and factions: about 25,500 places to spawn. Each zone is as it was when its own expansion was the newest.
- Merchants there sell their goods, and quest characters answer.
- Models that could only stand still now move and fight, among them the Coldain, the sirens and the Iksar skeletons.
- The old zones keep the creatures of March 2000. Which zones can be reached has not changed.

## Unreleased — The Temple of Solusek Ro opens

- Walking into the entrance in Lavastorm leads to the Temple of Solusek Ro. An unseen object across the tunnel stopped you instead of taking you in.
- A portal on a high sill takes you when you jump against it, as in the Feerrott and the Temple of Veeshan.
- Coming from North Kaladima no longer puts you on top of the tunnel.
- A new check walks a character into every zone line of a zone, with real movement and collision. See [zone lines](docs/reference/zone-lines.md#code-and-checks).

## Unreleased — Rainbows of light

- The painted rainbows in the Plane of Air are now soft bands of light with depth. They follow the arc and colours of the original picture, can be seen from every side and from inside, and shimmer and sparkle a little.
- The two small rainbows that teleport no longer show a grey rectangle around them in fog. They work as before.

## Unreleased — Swimmers stay in the water

- Creatures that live in water no longer walk through the air above it, as the goblins of Dagnor's Cauldron did. They swim under the surface with the swimming animation.
- Goblins and others that can walk come ashore after you and swim home afterwards. Fish never leave the water.
- Creatures no longer swim back and forth along a bank instead of climbing out.
- Walkers no longer cut through solid rock where there is no floor, as in the Qeynos sewers and Unrest. The rats, the wolf and the bat of the city quests stand on the ground.

## Unreleased — Real glass

- Painted windows are dark glass that you can see through from both sides, with a soft sheen that moves as you do. This covers Torment, Katta Castellum, the Plane of Knowledge, Mischief, Thurgadina, Sunset Home, Siren's Grotto, and the Planes of Justice and Tactics. The glass is still solid.
- In the Plane of Justice the emblem in the glass floors shows as an etching.
- The blue fire in the Planes of Earth, Innovation and Time moves: tinted glass with flames that climb, flicker and go out unevenly at the top. It was a still picture.
- More still pictures move with EverQuest's own frames, blended smoothly: the plasma lamps in Innovation, the glowing coals in the braziers of Tranquility and Bastion of Thunder, the mud in the Plane of Earth, the small rain in Tranquility, and the water in the buckets of Justice and Knowledge.
- The streams and waterfalls in the Planes of Nightmare, Storms and Time follow their bends with long white streaks, instead of straight stripes.

## Unreleased — Swimming where you are headed

- A swimmer's body points the way it moves: head down when diving, up when rising, and level along the surface.
- Stopping in water, lava or slime now plays the animation for treading water. At the surface only the head stays out.
- Swimming, treading, wading and standing blend into each other. The same goes for other players, test players and the character select screen.

## Unreleased — Shadowmen

- Shadowmen are faint, ghostly outlines, by day and by night. Before, nothing of them showed but the name.
- Their weapons, books and balls are plain to see. A weapon they hold is one you can loot. See [shadowmen](docs/reference/shadowmen.md).
- Game and server must both be updated.

## Unreleased — Puddles and red rain

- Rain leaves puddles on flat ground, with rings where drops hit. On slopes the water runs downhill, faster where it is steep. It all dries within some 8 minutes after the rain. Ground under a roof stays dry.
- The water is clear, and the ground shows through it. It is hard to see until the sun or moon catches its small waves and sparkles. Nothing glints while it rains or in shadow.
- It rains red in the Plane of Fear, and more often than before. Puddles and streams are red there too.
- The first rain no longer stops the game for a moment, and wet ground costs little on the graphics card.

## Unreleased — A bigger moon

- The moon is twice as wide and shows dark seas, craters and bright rays. Stars no longer shine through it.

## Unreleased — Online: the same creatures for everyone

- On a server, all players in a zone see and fight the same creatures. Damage, spells on them and whom they attack are shared.
- Doors, levers and lifts move for everyone.
- There is a [guide for hosts and players](docs/hosting.md).
- Players can resurrect each other and drag each other's corpses with leave (`/consent`).
- Players can trade items and money with each other.
- Real players can form groups and raids, talk in them, share experience, and heal and strengthen each other.
- Quests run on the server: talk is heard by those nearby, rewards go to whoever earned them, and called creatures are there for everyone.
- Things lying on the ground are there once, and the first to pick one up gets it.
- Everyone sees the same corpses. Loot left lying for 3 minutes is free for all.
- A creature killed by the first blow of a test player no longer gets up again at full health.
- Everyone who hurt a creature shares the experience. The loot goes to whoever did the most damage.
- The server needs the zone files once: start `server-files.cmd` on a computer that plays the game and copy the folder to the server. See [online play](docs/hosting.md#give-the-server-its-zones).
- Game and server must both be updated.

## Unreleased — Smooth maps to drag and click

- Maps of outdoor zones no longer show the triangles and squares the land is built from. Shores, roads and hills are smooth, and hills cover the water under them. Dungeon maps stay crisp.
- Drag the full map to look around. "Center on me" brings it back, and the header still moves the window.
- Point at a creature on either map to see its name. Click it to follow its trail, and click again to stop.
- The Plane of Hate's map shows the town instead of the lid over it.

## Unreleased — Molten lava

- Lava is no longer a painted picture. Dark crust drifts over glowing rock, cracks open and close, and lava falls run down. This covers every zone through Planes of Power.
- Under lava you plainly see your own character at the usual camera distance, and walls within some 15 m through a hot haze.
- A character who logged out in lava swims on the select screen in plain view, with a light orange tint. The same goes for water and slime in their own colors.

## Unreleased — Smoother falling

- The falling animation repeats without a pause for every race, instead of freezing on its last frame.
- Falling gets no faster than 30 meters a second. Before, long falls kept getting faster without a limit.
- The character no longer shakes on screen in a fall.
- Other players in the air show their jump or fall instead of running there. See [falling](docs/reference/combat-movement.md#falling).

## Unreleased — Epic weapons at their right size

- The Singing Short Sword and 46 other held models were read from EverQuest wrongly. Most epic weapons were gigantic, and wands, torches and two-handed swords sat beside the hand. The game reads them again once, at the next start. See [the extractor](docs/reference/eq-extractor.md).
- Drums and the tambourine rest against the palm in the off hand, under the hand that beats them, and no longer hang off the back of it.
- Dwarf men hold off-hand items at the same scale as in the main hand, not twice as big. The character window steps back for dwarf, troll and ogre bodies, so that both hands and the shield fit.
- Horns, orbs, wands and other held things that are not weapons show on the character window's doll too.
- The Fiery Avenger, SoulFire, the Flaming Sword of Xuzl and the Fiery Defender have blades of fire. See [equipment looks](docs/reference/equipment-looks.md).

## Unreleased — Maps under the open sky

- Under the open sky both maps show everything from above, at any height. Only under a roof do they show the floor you are on. Trees do not count as a roof, and doorways and bridges do not make the map flip.

## Unreleased — Compass and tracking tools

- A compass slides at the top of the screen as you turn. Drag it anywhere and resize it at its corners. A dot shows where the creature you follow is.
- The trail ends when you come within 10 m of the creature.
- The tracking list can be searched from a Tracking skill of 25, sorted from 60 and narrowed to kinds of creature from 100.
- The footprints on the mini map turn tracking off and on. "Hide map" on the full map leaves only the tracking list. Both are for those who can track. See [tracking](docs/reference/tracking.md).

## Unreleased — New maps, and tracking

- Both maps are drawn from the real terrain of each zone, with north up, trees, water, buildings and the ways to other zones. In dungeons and cities they show the floor you are on.
- The mini map has no frame. Drag its rim to resize it, and switch between a circle and a square with the button. Zone, time and position stand below it. The full map is resized at its corners.
- Rangers, Druids and Bards track from level 1, up to a skill of 200, 125 and 100. They see creatures in a ring that grows with the skill, and a list of them in the full map. Everyone else sees only the terrain.
- Click a creature in the list and a wisp of light runs along the ground to it, around walls and up stairs. The maps draw a line to it. Click it again to stop.
- Debug mode has "Raise or lower skills" to try any skill at any value. Your own values come back when you reset them. See [tracking and the maps](docs/reference/tracking.md).

## Unreleased — Water that holds you in every zone

- You swim in Cobalt Scar and in every other zone from Velious to Planes of Power, where you used to fall through. Their pools and waterfalls have the same moving water as the older zones. Lava burns there too, and the zone lines of those zones work.
- Pools that EverQuest painted but forgot to fill now hold you, such as those of the Halls of Honor. See [water](docs/reference/water.md#zones-and-gaps).

## Unreleased — Day, night, weather and zone moods

- It now rains and snows in every open zone that has weather. An invisible ceiling had kept Qeynos Hills, North Ro, Everfrost and others dry.
- Nights are brighter, so that you can play without a torch. Dungeons are slightly brighter too.
- The hard line below the horizon is gone, and Lavastorm has a red sky instead of a purple one.
- The sun crosses the sky in 48 minutes and the moon in 24. `/time` tells the hour.
- It rains and snows where EverQuest has it, never under a roof or in a cave. Heavy rain brings thunder.
- Every zone has its own fog and light. The Plane of Fear lies under a red night sky, Unrest and Mistmoore are always dark, and Greater Faydark is dimmer than open country. Dungeons no longer have daylight.
- In debug mode, `/time 9 pm` and `/weather rain`, `snow`, `clear` or `auto` change them. See [time, weather and zone moods](docs/reference/sky-and-weather.md).

## Unreleased — Class and level skill ceilings

Imported 22,424 TAKP cap rows for the fourteen classic classes through level 50. Bards no longer qualify for Feign Death. [Details](docs/reference/skill-caps.md)

## Unreleased — Online play, first step

- `server.cmd` runs a server without graphics on any Windows computer. **Change Server** at character select leads to the list of servers and the login.
- Players on the same server see each other move, sit, wave and change zones. Say, shout, tells and `/who` reach other people.
- Every server is a world of its own. A character plays only on the server that made it. Your characters so far belong to the private world of your computer and are unchanged.
- Creatures are not shared yet. Each player still fights their own copy of the zone. See [online play](docs/reference/online.md).

## Unreleased — Foraging and fishing by zone and skill

Imported 1,213 forage and 149 fishing records. The server can resolve an attempt without changing inventory. [Details](docs/reference/gathering.md)

## Unreleased — Faster levels, and deaths that matter

- Kills give as much experience as on Project 1999, 5 to 15 times more than before. Good zones such as Crushbone pay more, light blue creatures half, green ones nothing. Consider colors follow the same table.
- When you die, everything you wear and carry stays on your corpse. Click it to take it all back, or use `/corpse` to find it or drag it.
- You never lose experience or a level. The next 10% of the level is earned at half the rate instead.
- You wake at your bind point. Casters and priests can move it with Bind Affinity.
- Clerics learn Revive, Resuscitate and Resurrection. A cleric test player in your group raises you after the fight, unless you type `/release`.

## Unreleased — Casting, walking and level sounds

Successful spells and bard songs play local effects. Ground travel alternates footsteps and a level gain plays the local levelup cue. [Details](docs/reference/player-sounds.md)

## Unreleased — Local zone music and fades

The client plays local zone music with fades and Environment volume. No audio assets are bundled. [Details](docs/reference/zone-music.md)

## Unreleased — Tradeskill recipes and combine rolls

Imported 7,399 recipes and 277 object records. Combines validate quantities, trades, containers and era gates and return products, failure returns and skill gains. [Details](docs/reference/tradeskills.md)

## Unreleased — New characters step out of the mist

The create character screen loads only the surroundings of each starting place and hides the rest in mist. All of them are prepared ahead, so another race appears in about a tenth of a second and another gender or face at once. When you enter the game, the mist spreads out and vanishes while the real zone takes its place. New characters no longer start facing a wall, and the camera keeps its distance from whoever does.

## Unreleased — Turn-ins that did nothing

Every new character's guild note is now taken in the city where they begin. New characters of some deities start in another city for that, as in EverQuest, and the journal names the guild master who takes the note. Existing characters keep their home and get the right note. Guild masters and others with an apostrophe in their name take part in their quests again, and trades that earn only words, faction or a spell can be made and completed. See [quests](docs/reference/quests.md).

## Unreleased — Slime is a liquid too

You no longer walk through the slime in Guk, Runnyeye and Cazic-Thule as if it were air. It swims like water, with a murky green view inside, and does no damage.

## Unreleased — Lava is a liquid, and it burns

- Lava now behaves like thick water. You wade and swim in it more slowly than in water, it splashes and glows, and under the surface you see almost nothing.
- It burns at once and then every two seconds, for 42 without fire gear and less with fire resistance, down to 10. Levitating over it is safe. The ring of fire in the Plane of Fear burns the same way.
- Creatures are not hurt by lava, and they swim after you through it.

## Unreleased — Floors you could see through from below

EverQuest left out the underside of some floors, so from the pool under North Freeport's marble hall Lanis Herion seemed to float: you looked straight through the balcony she stands on. Such floors now get an underside when a zone loads, in every zone, and ceilings that show from above get a top. Glass skylights stay open to the sky.

## Unreleased — Targeting stays out of the chat

Picking a target by click, Tab, name or party window no longer writes a line in the chat, and neither does Tab when nothing is in range.

## Unreleased — Full speed on stairs

Stairs no longer slow you down, in either direction. EverQuest's usual one-foot steps used to count as a wall and could stop a climb almost completely, and ramps slowed you more the steeper they were. Stairs drawn as ramps look no different from hills to the game, so hills up to 65 degrees now keep full speed as well. Chasing mobs keep their pace on stairs too. See [stairs and slopes](docs/reference/combat-movement.md#stairs-and-slopes).

## Unreleased — A rare crash while entering a zone

Creatures of one kind share their animations. Building one in the background could throw away the running animation of another, which now and then closed the game while a zone was loading. Shared animations are now left alone once they are set up.

## Unreleased — Clicking no longer freezes the game

Clicking a townsperson or creature held the game up for about a tenth of a second, and longer in a crowd. It now takes about a millisecond. The first target of a session and messages in the chat no longer cause a stutter either.

## Unreleased — Auto-sell pays half

The auto-sell loot rule now pays half of an item's value and leaves No Drop items on the corpse. The Sell button in the inventory is gone, so merchants pay best.

## Unreleased — blue, purple and green flames

- The flat blue flames in Thurgadin, Icewell Keep, Skyshrine, the Tower of Frozen Shadow and the Plane of Mischief, the green ones in Skyshrine and the purple hearth in Veksar are now volumetric, in their own colors, with the same heat shimmer as other fires.

## Unreleased — Monks punch with both hands

A monk's empty off hand now punches as well, bare-handed or beside a one-handed weapon.

## Unreleased — Sell to merchants, and right-click to trade

The merchant window has a Sell tab with everything in your bags, singly or by the stack. Merchants pay EverQuest's price, about 80% of an item's value at 75 charisma, and more with charisma or their good regard. No Drop items are refused. A right-click on a merchant opens the shop without hailing. The window has the look of the new dialog window. See [merchants](docs/reference/merchants.md).

## Unreleased — Double Attack works

Warriors and monks learn Double Attack at level 15, rogues at 16, and paladins, rangers and shadow knights at 20. A swing then often lands two blows, about half of the time at level 50. The off hand joins in from skill 150. Bards no longer have the skill. See [combat](docs/reference/combat-movement.md#blows-and-armor).

## Unreleased — Words from Norrath, and a clean exit

Races, classes and deities on the create character screen are described the way EverQuest's own creation texts speak, and the panels have a darker shade behind them. Closing the game while a character is still loading no longer hangs or crashes.

## Unreleased — A smaller dialog window and a quest tracker

Dialog responses now stand under the text, and the window is only as tall as its content. The tracker lists every quest you track, each with a short line on what it still needs. Click one to open it in the journal. Tracked quests are saved with the character.

## Unreleased — Heat shimmer over fires

What stands behind a torch, candle, brazier, campfire or the fire ring in the Plane of Fear now shimmers in the heat, as it does behind steam. The torch in your hand does it too. See [fire](docs/reference/fire.md).

## Unreleased — Volumetric steam and smoke

The flat steam and smoke pictures are gone from all 30 zones that have them, such as Lavastorm, Solusek's Eye, Steamfont and Veeshan's Peak. Steam now rises in real volume, you can walk through it, and what stands behind it shimmers in the heat. In zones where a mistake hid the smoke completely, it shows again. See [steam and smoke](docs/reference/smoke.md).

## Unreleased — Every class has its spells through level 50

All casting classes and bards now have EverQuest's own spells and songs up to level 50, 962 in all, from the game's spell file of March 2000: Complete Healing, Ice Comet, the Symbols, shaman slows, real pets, illusions, runes, rains and damage shields. Guild merchants sell the scrolls. Spells of one kind no longer add up; the stronger one holds. Some spells the game taught too early moved to their real level, such as Clarity to 29 and Greater Healing to 24, and invented ones above level 20 are gone. Test players use the new spells. See [class spells](docs/reference/class-spells.md).

## Unreleased — Create character in the world, and smoother play

A new character stands where EverQuest starts them, and the place changes with race and class. Any race can be picked. When it cannot be the chosen class, the race's usual class takes over. The face buttons show the real faces (eight, or seven for human and dwarf women, as the models have), and the classes show EverQuest's own moving pictures, copied once from the local install. New characters begin at EverQuest's coordinates and facing instead of on a ring around the zone's middle.

Enter World starts the swing at once and loads the game behind it. The swing lasts as long as the loading, but never less than 2.4 seconds. Zones are drawn in 512 m blocks, creatures far away are not drawn, and saving writes its files on another thread.

## Unreleased — Velious armor, and gaps filled in the later zones

About 1,100 armor pieces from Velious and later show their own textures on all 24 bodies, in place of the older leather, chain, plate and monk armor. The mirrors in the Tower of Frozen Shadow take you to a floor when you hold its key. Zone lines and portals in the Planes of Power that dropped you outside the zone now land on the ground, and the doors, crates and boards that were invisible show. The later zones stay closed in normal play.

## Unreleased — Melee damage and rest as in EverQuest

Armor of creatures took about 80% off every weapon blow at level 50. Blows now use EverQuest's own roll of offense against mitigation, for you, pets, guards and test players. Health and mana come back by themselves, faster when you sit, and much faster for those who can meditate. Casting needs you to stand, and whatever hits you while you sit always hits for full damage. See [combat](docs/reference/combat-movement.md#blows-and-armor).

## Unreleased — Creatures fight their enemies, and Alliance spells work

Creatures whose factions hate each other now fight, such as bandits and lions in the Karanas. You get no experience, loot or faction for what they kill. Enchanters get Alliance and Benevolence, and bards get Cinda's Charismatic Carillon, which lift your standing with the target's faction until you leave the zone. Items that cast Alliance work too. Characters that change sides in a quest now do, and some merchants keep goods back from customers who only got in with a spell.

## Unreleased — Doors the right way up

The pictures on doors, gates, levers and lifts were upside down in every zone. They now stand upright, also in the zones that come from the second EverQuest installation.

## Unreleased — Death ends every effect

Dying now removes every spell and song on you: fear, stun, mesmerize, root, snare, poison and also your buffs. Before, you came back with whatever had not run out. Effects of worn items stay. The same holds for test players.

## Unreleased — Geared groups and raids that fight for real

`/summongroup` and `/summonraid` take a gear level (basic, medium or best), a character level and classes, as in `/summonraid best 50` or `/summongroup medium 30 warrior cleric bard`. `/bot` takes the same words. All 14 classes come with every ability of their class and use them on the mobs around: they pull, tank, taunt, heal, buff, put extra mobs to sleep, sing and send their pets. Mobs keep track of who they hate most, so they can turn from you to a test player and back. Kills of your group share experience. Buffs of six classes can now be cast on others. `/bot hold` stops the pulling. See [test players](docs/reference/test-players.md).

## Unreleased — Zone files for Velious, Luclin and Planes of Power

The extractor from the Minecraft project now lives here, in `tools/EqExtractor`, and can add a second EverQuest installation to the first. From the client that Project Quarm uses it added 74 zones, so every zone through Planes of Power has its files, zone lines and door models. Zones that already worked are untouched, and later expansions stay closed. Invisible walls in zones no longer show as colored surfaces. See [the extractor](docs/reference/eq-extractor.md).

## Unreleased — See your character in the world before you enter it

Character select now shows the chosen character where they logged out, in their own zone and gear. Nothing else lives there yet. Drag to look around and scroll to move in to the face. Choosing another character takes you to their place.

Enter World starts the game around the character: the camera swings behind them while creatures, doors and the interface fade in. Exit to Character Select swings back to the front. A new character gets the same swing after the loading screen. See [character select](docs/reference/character-select.md).

Zones with many creatures also load much faster. Greater Faydark spent about 8 seconds copying creature models and now spends less than a tenth of a second.

## Unreleased — Summon any creature by name in debug mode

The debug window (F8) has a Creatures tab with about 7,500 creatures, from a gnoll pup to Lord Nagafen: everything in the classic zones, and the quest creatures of later ones. In chat, `/summonmob` does the same and suggests names while you type, as in `/summonmob Lord Nagafen` or `/summonmob a gnoll 5`. A summoned creature fights, casts, gives experience, drops loot and changes factions as it does in its own zone. The old list of plain models is under Models.

## Unreleased — The game is called EverQuest

Camp Check is now EverQuest on every screen, in the window title, in reports and in log messages. Characters, settings and window positions stay in the folder they were in, `%APPDATA%\\Godot\\app_userdata\\Camp Check`.

## Unreleased — EverQuest's quests

Quests through Planes of Power now run from the original server scripts: 3,977 creatures talk, and there are 1,777 trades with a reward. Click a response or type the words in brackets. Hand items over from the dialog or by dropping them on the creature. The journal notes each trade you hear about. Quest items lie on the ground, new characters carry their guild note, and rewards change your factions. The Journeyman's Boots quest works. Gkzzallk and Hollish Tnoops can now appear. See [quests](docs/reference/quests.md) for the gaps.

## Unreleased — Real zone lines, boats and travel spells

Zone lines are now where EverQuest had them, in every classic zone, and you arrive where EverQuest put you, facing the right way. Before, they were guessed circles in about 25 zones, and dungeons had none. A zone you have not visited yet is prepared when you walk in. Falling out of the Plane of Sky lands you in East Freeport.

Ships lie at the piers of Freeport, the Ocean of Tears, Butcherblock, Qeynos, Erud's Crossing and Erudin. Click one to sail. They do not move yet. Casters have Gate, druids their rings and circles, and wizards their gates, portals and the way to the Planes of Hate and Sky.

Links through Planes of Power are in the data but closed. See [zone lines](docs/reference/zone-lines.md).

## Unreleased — Factions

Every EverQuest faction up to Planes of Power now counts. Kills change your standing with the classic messages, and it is saved with your character. Guards and townspeople who hate you attack on sight and can be fought, so a dark elf is no longer safe in Kelethin. Merchants refuse people they dislike and charge friends less. You can attack peaceful townspeople by pressing attack twice, and their friends will help them. `/con` shows how the target regards you, and `/faction` lists your standings. See [factions](docs/reference/factions.md).

## Unreleased — A new loading screen

The loading screen shows the original EverQuest painting of Firiona Vie, says EverQuest, and has the same window style as the rest of the game. The painting is copied from the local EverQuest install the first time the game starts and is not stored on GitHub. Without it the screen has a plain dark background.

## Unreleased — Doors, levers and lifts

Every zone has its doors, levers, gates and drawbridges, where EverQuest has them and with its own models and sounds. Click one, or press **U** for the nearest. Locked doors need their key or a rogue with lockpicks. The three lifts of Kelethin and the lift of Paineel carry you up and down. Mistmoore and the City of Mist have theirs too, not yet tried. The runed platforms of the Plane of Sky show their real model. The data covers all zones up to Planes of Power. How fast things move is an estimate. See [doors](docs/reference/doors.md).

## Unreleased — Coins collect themselves, and a new character sheet layout

Coins from a kill go straight into your purse, and a corpse that held only coins no longer needs looting. Coins still waiting on corpses in an older save are collected when it loads. Raid loot still goes to whoever it is assigned to. On the character sheet, armor is on the left, jewelry and the face slot on the right, and weapons and ammo below the character. Health and endurance bars are gone from there, and experience sits under the stats. Item icons fill their cells, and stack sizes and charges are in the tooltip.

## Unreleased — Every EverQuest item up to Planes of Power

22,885 more items are in the game with their real stats, icons, looks and effects, about 26,900 in all. Creatures and merchants still have only what they had in March 2000, so the rest comes from the debug item giver. Focus effects, elemental and bane damage, and required and recommended levels now work, also on the older items. 128 items cast something the game does not have yet, such as horses, and say so. See [item catalog](docs/reference/item-catalog.md).

## Unreleased — Give yourself any item in debug mode

The debug window (F8) has a Give items tab beside Teleport. Search every item in the game by name, set an amount and click Give item. In chat, `/give` does the same and suggests item names while you type, as in `/give bone chips 20`. Both need debug mode. What does not fit in the inventory is not given.

## Unreleased — Group and raid windows, and asking for an invite

The group window has no header, Leave button or separate boxes around its members. Each member keeps a row for buffs and debuffs, so nothing moves when they run out. Click a member to target them, and drag anywhere on the window to move it.

The raid window rearranges its groups and rows when a side or corner is dragged, as hotbars and bags do, and nothing in it changes size. Its class icons are small. The loot rule, Leave and Disband are in its right-click menu.

`/summongroup` and `/summonraid` bring test players with one free spot. Send any of them a tell such as `/tell Orlen invite please`, and their leader invites you to the group, or to the raid when that group is full. A window asks whether to join. `/leave`, or a right-click on your own target frame, leaves, and the next in line takes over the group and the raid. Small drawn icons are sharper everywhere. See [test players](docs/reference/test-players.md#local-groups-and-raids).

## Unreleased — Giants get their own heads, shields turn around, torches burn

Fire, hill, sand and ice giants no longer have a cyclops head. Every creature now wears the head that EverQuest lists for it, which also corrects polar bears, spirocs, Lady Vox, some golems and several town guards. Shields stand upright with their painted side out. Held torches burn with the volumetric fire, in either hand and on the character sheet.

## Unreleased — Gear looks as it does in EverQuest

Armor, robes, helmets, weapons and shields now use the material, color and model from EverQuest's item data, on all twelve races and both genders. Robes and helmets have their real shapes. Items without a color are no longer gray, and monks get their own armor. The off hand is drawn too, on the player and on the character sheet. Torches, lutes, drums and shovels are held the right way. 14 items have no match and are listed in [equipment looks](docs/reference/equipment-looks.md).

## Unreleased — Item effects work

Right-click an item to use it, in a bag or worn. The Manastone turns health into mana, the Guise of the Deceiver makes its wearer a dark elf, whom others then judge by that race, and wands, potions and summoning items do what they did in EverQuest. 100 items can be used. Charges are counted and saved.

Weapons with a proc cast it in combat, from either hand, and rogues can poison their blade. Worn effects last while the item is on. Invisibility, levitation, Divine Aura and Gate now work through items. Double-click a buff to remove it. Spells and the proc chance come from a later emulator set to March 2000. See [item effects](docs/reference/item-effects.md).

## Unreleased — Travel in the Plane of Sky

Runed platforms now join the islands of the Plane of Sky. Each needs its key, which stays with the player. Sirran the Lunatic trades the keys for what each island's creatures drop, and the Key Master sells the first ones. Click the trade when talking to Sirran, or click the item onto him. The deaths of the Protector of Sky, Gorgalosk, the Keeper of Souls and the Spiroc Lord now bring the right Sirran, and so does the Sister of the Spire's. The platforms use a stand-in model. See [Plane of Sky travel](docs/reference/plane-of-sky.md).

## Unreleased — Dragons and every other model at EverQuest size

Lord Nagafen and Lady Vox stand 9.7 m tall and 21 m long instead of the height of a man. Every creature is now drawn as EverQuest does it, at its model's own size times its listed size, so rats, snakes and fish are small again, giants and treants tower, and flyers hover. Women of most races are a little shorter than men. Melee reach grows with the body.

Evil eyes, fae drakes, the Eye of Veeshan, Kerrans and some wolves used the wrong model and are corrected. Qeynos citizens and imps move instead of standing frozen. See [model sizes](docs/reference/model-sizes.md).

## Unreleased — Merchants sell their wares

1,024 merchants sell what their EverQuest counterparts sold, from water flasks to spell scrolls, at prices that charisma lowers. Goods go to the inventory, singly or by the stack. Most merchants open their wares as soon as you talk to them. Class scrolls above level 20 now cost what the scroll of that name costs in EverQuest. The lists come from a later emulator database set to March 2000. 13 merchants stay empty, and most of the scrolls belong to spells the game does not have yet. See [merchants](docs/reference/merchants.md).

## Unreleased — Shoulder, back, off-hand, range and ammo slots

The character has all 21 gear slots. Cloaks, shoulder pieces, shields, bows and arrows can be worn, their stats count, and the new slots are below the figure on the character sheet. Arrows are worn as a stack. Rings, earrings and bracelets now fit either slot of their pair.

Classes with Dual Wield can hold a second one-handed weapon, which strikes on its own timer. Two-handed weapons need an empty off hand. Shadowknights no longer have Dual Wield, and the other classes get it at a set level. Worn haste now speeds up attacks, which it had not done before, and only the strongest item counts.

Bows and most instruments leave the main hand. Older saves load, and such items move to their new slot or to the inventory. Bows, throwing weapons and arrows cannot be fired yet. See [gear slots](docs/reference/loot-and-inventory.md#gear-slots).

## Unreleased — Every launch zone has its population

72 launch zones now hold their researched creatures: 10,924 spawn points with their own timers, chances, hours, routes and factions. Rare creatures share pools with their placeholders, Quillmane included. Night and day change who is out. Deaths can bring something else, which builds the Plane of Sky boss chain. Creatures attack on sight by the character's race, class and deity.

Weights, timers and routes are a reconstruction from a later emulator database, because no 1999 values were found. 422 creatures use levels and hit points seen in game around January 2000 instead. `/time` shows Norrath's time. The state is March 2000, with the rebuilt Splitpaw. Older saves start these zones fresh and keep the character. See [zone populations](docs/reference/zone-populations.md).

## Unreleased — Loot of March 2000 and every removed drop

Loot now matches March 2000, like the raid bosses and mob spells. The quest pieces from around the opening of the Temple of Solusek Ro drop, along with Ravenscale armor, the Mask of Deception and the loot of the rebuilt Splitpaw. The 28 items that had been taken out by then drop as well, such as the Manastone, Guise of the Deceiver, Rubicite armor, Box of Abu-Kar and Drelzna's Journeyman's Boots. Where an old and a new item had the same place, each gets half the chance. See [the era](docs/reference/loot-tables.md#era).

## Unreleased — Launch drops and magic weapons

Evil eyes in Lower Guk drop the Manastone and ghoul assassins the Guise of the Deceiver, as an October 1999 list shows. Their chances are inferred from the same list. See [period evidence](docs/reference/loot-tables.md#period-evidence).

Items know whether they are magic. Creatures such as will-o-wisps are now only hurt by magic weapons, a monk's fists from level 30, or the fists of a monk or bard in magic gloves.

## Unreleased — Raid boss mechanics

22 raid bosses fight as they did around March 2000: Lord Nagafen, Lady Vox, Phinigel Autropos, Master Yael, five in the Plane of Fear, two in the Plane of Hate and eleven in the Plane of Sky. Dragons breathe, roar in fear and strip buffs. Cazic Thule, Innoruuk and others shout a name and kill its owner. Cazic Thule calls his whole plane, and fighting his dracoliche or golems wakes him. The Maestro heals by what his area lifetap takes. Avatar Power and Gravity Flux throw the player. Rampage and flurry are off for them, because they came later. See [raid bosses](docs/reference/raid-bosses.md) and [the research](docs/research/raid-mobs/README.md).

For every creature: a frightened player now runs instead of standing still, and summoning needs more than 10% damage done to the summoner.

CAMP_CHECK_RAID_ONLY checks the rules, or how they act in a zone. All 22 come up in their zones. Sirran's riddle on the sixth island calls the Sister of the Spire, and Gorgalosk's talk can end in a fight ([the words](docs/reference/raid-bosses.md#conversations)). Cazic Thule's return now really refills the Plane of Fear, because the rule had been missing from the zone's data.

## Unreleased — Mob classes, spells and abilities

Mobs have their EverQuest class with mana, stamina, resists and abilities, and use them. Casters nuke, heal, root, snare, slow, buff themselves and call pets. Warriors bash and kick, rogues backstab, monks strike and shadowknights use Harm Touch. Snakes poison, ghouls root, and strong creatures summon or enrage. The player's spells can now be resisted, and creatures immune to stun, mez, charm, fear, snare, magic or weapons are. Mobs from level 8 can attack twice. The data covers 6,898 creatures in the 73 launch zones and Greater Faydark. It is a later reconstruction and not launch data. See [mob classes](docs/reference/mob-classes.md).

Spells follow the game's own spell file of 14 March 2000, just before the first expansion: no spells above level 50, no rampage and no flurry, which came later. 27 creatures call the pets that players saw them with around January 2000.

CAMP_CHECK_MOBCLASS_ONLY checks the rules and a casting fight.

## Unreleased — Loot tables

Every creature in the 73 launch zones and Greater Faydark drops its own items and coin at its own chances, raid bosses included. This replaces the placeholder materials and Field Pouch. 2,291 dropped items are in the game, and hand-written items with the same name now have the sourced stats, classes and sell value. The rates come from a later emulator database, because no 1999 rates were found. See [loot tables](docs/reference/loot-tables.md) for the era and gaps, and [loot by zone](docs/research/loot/README.md) for the chances.

Two debug gear sets changed because their class cannot wear the old piece: Medium face for druids and pure casters, and Best in Slot neck for casters and priests.

The chat and loot, inventory and combat checks and the full self-test passed on a test zone without EverQuest files. The icon pictures were not checked on screen.

## Unreleased — All abilities and an icon picker in debug mode

The debug window (F8) has two new buttons.

Use all abilities lets the character use every spell, song and ability of every class. They need no level, mana or class skill, do not fizzle, and are not interrupted by hits. Range, targets, reuse timers and moving still count. The spell book lists every class and every class gets Melody slots. Nothing is learned, casting raises no skill, and hotbar and Melody slots have a separate debug set. Turning it off, or turning debug mode off, brings back the learned abilities and the normal slots, and ends borrowed songs, buffs and pets. Experience and loot from kills are real either way.

Pick icons lists every spell, song, ability and item, with tabs for what is missing or borrowed, and assigns any EverQuest icon with a click. Picks are saved in `%APPDATA%\CampCheck\icon-choices.json`. See [icons](docs/reference/icons.md#picking-icons-by-hand).

## Unreleased — Click to pick up items

Clicking an item puts it on the cursor and clicking again drops it or swaps it with the item there. Escape puts it back. Shift-click equips and unequips without replacing worn gear, and Ctrl-click asks how many of a stack to take. Dragging still works.

CAMP_CHECK_INVENTORY_ONLY covers these with pointer events.

## Unreleased — EverQuest icons

Spells, songs and items show their real EverQuest icons in the hotbars, spell book, Melody slots, song row, buff strips, bags, worn gear, loot window, scroll merchants and quest rewards. The icons are copied once from the EverQuest Legends install into the local asset folder. Without them the game keeps its drawn symbols. Some spells and items borrow a close match, and 25 class skills keep a drawn symbol. See [icons](docs/reference/icons.md) for both lists.

CAMP_CHECK_ICONS_ONLY passed on screen, as did the inventory, melody, chat and loot, and combat checks. The full self-test has the same 3 terrain detail failures as before.

## Unreleased — Landing into a run

A running or walking jump now fades back into the stride over a quarter of a second and picks up the closest step. The fade used to run at the speed of the run clip and was over in about 0.05 s. The same fix gives every other fade into a walk or run its full length, for mobs too. CAMP_CHECK_BLEND_ONLY now jumps at a walk and a run and measures the landing.

## Unreleased — Animation blending

Walking and running mix by speed with the feet in step. Swings, flinches and emotes use the upper body while the legs keep moving, for the player and for mobs that stand on two legs. Every other change of animation has a short crossfade, and a dying mob falls from what it was doing. See [combat movement](docs/reference/combat-movement.md#animation-blending).

CAMP_CHECK_BLEND_ONLY looks for bones that jump between frames. It passed, as did the instrument, melody, combat, inventory, chat and loot, swim, chase, guard and temper checks. The full self-test has the same 3 terrain detail failures as before.

## Unreleased — Volumetric fire

Every painted fire in the zones is now volumetric: torches, braziers, campfires, lanterns, the blue, green and red fires, three painted fireplaces and the ring around the temple in the Plane of Fear. See [fire](docs/reference/fire.md).

Checked with pictures in Butcherblock, Greater Faydark, the Plane of Fear, Highpass, Runnyeye, Grobb and Neriak. On an RTX 3070 Laptop at 3440x1440 the ring costs 0.3 to 1.4 ms of GPU time from outside or above and 2.6 ms with the camera in the flames. Torches and campfires cost under 1 ms. The full self-test has the same 3 terrain detail failures as before.

## Unreleased — Instruments on the move

Bards play their instrument from the chest up while the legs keep walking or running. Standing still, the whole body plays. A swing takes the arms back before the hit lands, and the instrument returns after it while the song goes on. Wind songs now use the wind instrument clip instead of the spell gesture. Sung songs have no instrument and only gesture while standing. See [combat movement](docs/reference/combat-movement.md).

CAMP_CHECK_INSTRUMENT_ONLY compares the final pose with both source clips and fights a mob mid-song. CAMP_CHECK_OFFSCREEN=1 keeps the window of a visual check off the desktop. The melody and combat checks passed. The full self-test has the same 3 terrain detail failures as before.

## Unreleased — Environment volume and shallower plunges

Added an Environment Volume slider for water sounds. Swimming at the surface sounds every 2.4 s instead of at every stroke, and wading steps are quieter, smaller and vary from step to step. A fall into water ends about 3 m down from any height. See [water](docs/reference/water.md). The dive check covers falls up to 150 m.

## Unreleased — Bard song row

A row above the cast bar shows the bard's songs in playing order, apart from the buff and debuff strips. Each icon has its place in the order, the seconds left and a bar underneath. The song being sung is outlined and named on top. Red means six seconds or less. While Melody runs the row follows its slots. By hand, a song keeps its place from the first time it is sung until it fades. Songs on enemies count too, and drop out when the enemy dies. The row moves and resizes like the buff strips and hides when nothing is playing.

The full self-test (91 checks, on the small test zone) and CAMP_CHECK_MELODY_ONLY passed, the latter also on screen.

## Unreleased — Bard Melody slots

Bards have five Melody slots above the inventory in the character sheet. Clicking one opens the spell book on songs, and clicking a learned song fills the slot. Right-click clears it. Play, the Melody ability and /melody start or stop the rotation, which sings the filled slots in order. A song sung by hand ends it. The slots are saved with the character.

CAMP_CHECK_MELODY_ONLY drives the slots and book with pointer events. It passed on screen, and the combat, chat and inventory checks passed headlessly.

## Unreleased — Guard kills

Guard kills give no experience, loot or quest credit, and the body vanishes after 5 seconds. The guard turns to the next mob in range at once, or stands over the body before going home. Guards go at most 60 m from their post, 5 times their 12 m aggro range. See [combat movement](docs/reference/combat-movement.md). The guards, chase, temper and combat checks passed.

## Unreleased — Swimming height

Holding Space while swimming stops with only the head above the water. Before, the whole body rose out of it.

## Unreleased — Bag windows and drag and drop

Each bag opens in its own window that moves, snaps, rewraps and locks like a hotbar, and its layout is saved with the bag. Items and equipment move only by drag and drop. Clicking is left for selling, buying and collecting loot. Loot can also be dragged straight into a slot.

CAMP_CHECK_INVENTORY_ONLY drives all of this with pointer events and passed headlessly and on screen, and the chat and loot check still passes.

## Unreleased — Swimming controls and splashes

Swimming now uses the flying controls: Space goes up, Shift goes down and the camera's tilt no longer matters. Anyone falling into water makes a splash, and so does each stride through water too shallow to swim in. A swimmer over a shallow bottom stands up instead of hovering. See [water](docs/reference/water.md). The dive, swim, chase, guards, temper and combat checks passed. The splash pictures are from Butcherblock.

## Unreleased — Target outline stays behind closer models

The target outline compares its own depth with the scene at every pixel, so the player, other mobs, weapons and walls hide it wherever they are closer to the camera. It previously used one distance for the whole target, which let a large mob's outline show through a player standing next to it. The line still shows where a foot meets the ground.

CAMP_CHECK_FEEL_ONLY=outline (needs a display) saves pictures of a targeted dragon with the player and an orc in front and behind. They were viewed with glow on. The combat check passed and the full self-test has the same nine failures as before. Partly transparent models still use the old single distance.

## Unreleased — Aggro, fleeing, swimming, sounds and water

Orcs in Greater Faydark attack on sight, and a hurt mob calls nearby mobs of its own kind. Lone hurt mobs flee. Attack can be armed from any distance and starts on closing in. Melee damage lands 0.3 s into the swing, with a flinch and the classic sounds read from the installed EverQuest client. The player can swim. A shader replaces the painted water and waterfall textures, and the view tints and wobbles slightly under water. Mobs still stack inside each other on purpose. See [combat movement](docs/reference/combat-movement.md) and [water](docs/reference/water.md).

CAMP_CHECK_FEEL_ONLY chase, guards, temper, swim and dive passed headlessly, as did the combat, Faydark, slopes and chat checks. The full self-test has the same nine failures as before. Water was viewed only in Butcherblock. Waterfalls and other zones, and the sounds as heard in play, remain unverified.

## Unreleased — Combat feel

Mobs chase at 96% of the default run speed, stop inside melee range and never leash unless flagged as a raid boss. They steer around obstacles, follow the player's trail between levels and swim in three dimensions. Player melee needs range and facing. Guards attack nearby mobs and return to their posts. Spell sheets now play one frame at a time and the right way up. See [combat movement](docs/reference/combat-movement.md).

CAMP_CHECK_FEEL_ONLY chase, guards and swim passed headlessly, and the combat, Faydark and chat checks still pass. The full self-test has the same nine failures as before.

## Unreleased — Second batch of Greater Faydark mob reports

Basilisk hatchlings use the alligator model instead of the lizard man. Bats fly clear of the ground through their whole wing cycle and wait at most three seconds per waypoint. Small creatures with one gait play it at full speed. The reported black wolf and five decaying skeletons walk short local loops. The Priest of Discord has face 4, the Robe of Discord and the Staff of Discord. The orc legionnaire's 12% chance is unchanged. See the [population handoff](docs/reference/gfaydark-population.md).

## Unreleased — Debug preferences on login

CharacterSave now saves debug mode per character and restores it through the Escape menu toggle. While enabled, flight, movement speed and F8 panel visibility return on login. Exiting through Escape captures the panel's previous visibility. Older records default to debug off. Player protection and the protection toggle for newly summoned mobs remain session settings. The isolated headless debug check passed a disk round trip with Escape open.

## Unreleased — Greater Faydark mob reports and Crushbone orcs

Use orc skin 01 in Greater Faydark and Crushbone and widow skin 01 in Greater Faydark. Corrected 50 civilian models, added four local bat loops including a conditional route for the shared wasp spawn, and added walk/run animation fallback. The [population handoff](docs/reference/gfaydark-population.md) records the affected spawn IDs, source evidence and headless checks.

## Unreleased — Standing height, resizing, chat and macros

- NearMobTemplate now calculates standing bounds from idle bone tracks, inverse binds and weighted vertices once per template. Removed the delayed live pose sample and headless bypass. Player, world actors and near mobs use the same fit. Preserve the separate airborne bat and elongated body placement rules.
- WindowGesture adds directional cursors. Chat panels snap on release. Hotbar edges and corners snap to the five-pixel grid during resizing. Releasing fits the frame to the icons while preserving the opposite edge where space permits. HotbarSave retains the column count and ignores obsolete frame dimensions. Width determines wrapping and a vertical edge sets row capacity.
- ChatSuggestions adds command and macro name completion. MacroWindow and MacroBook support per-character editing, saved hotbar actions, waits and independent timers. See [chat and macro controls](docs/reference/chat-and-reports.md).
- CAMP_CHECK_CHAT_ONLY passed headlessly. The test checked 5/5/2 slot positions, live grid snapping, fitting to icons on release, typeahead, hotbar execution, macro restrictions, persistence and log handling. All 23 loaded actor templates produced standing bounds. The Wood Elf Bard had 0.0144 m clearance relative to the player origin. Other zones and manual cursor appearance remain unverified.

## Unreleased — Weapon grip after revival

Reproduced the Wood Elf wrist retaining a sideways rotation after death. The death animation twists fi_r2 while the idle pose uses its rest rotation. PlayerController now enables deterministic animation blending for all player clips and evaluates idle immediately on revival. Keep the hand-driven socket and shared grip calibration. Do not apply a second weapon offset on death.

The CAMP_CHECK_GRIP_TEST check now exercises fatal damage, respawn and idle recovery after a swing. The Wood Elf Bard's sword had model-space Y of 0.980 before death, 0.212 on the broken revival and 0.973 after the fix. Attack sweep was 79.3 degrees with no measured socket drift. The check compares against the current shared direction. Other rigs remain unverified.

## Unreleased — Chat and mob reports

Added per-character append-only logs, dark grid-snapped chat windows with saved routing and a subset of classic commands. Social messages stay local. Target reports are separate JSON lines and only rotate through an explicit archive action. See [commands, paths and test coverage](docs/reference/chat-and-reports.md). The headless chat check passed with temporary files.

## Unreleased — Greater Faydark population

Greater Faydark now loads 382 actors and 234 patrol grids. Corrected the zone axes and added floor selection for overlapping Kelethin platforms. Existing world saves migrate authored placements while retaining matching death timers and debug spawns.

Imported 83 multi-entry spawn groups. Roll eligible types at first population and respawn, retain the occupant on reload and apply quest credit by actual mob. Added the Salani/Kindl cycle and optional epic-era Faelin placeholder. See the [population handoff](docs/reference/gfaydark-population.md) for rates, eligibility and save compatibility.

## Unreleased — Long falls

- Removed the 25-meter drop and horizontal boundary rescue triggers. WorldSession records the lowest collision vertex at load time. PlayerController returns to the last safe ground only after the entire capsule falls below that height.

## Unreleased — Hill movement

- PlayerController preserves the requested horizontal heading by solving for the uphill or downhill component before normalizing surface speed. Travel stays at full speed through 60 degrees and loses two percentage points per degree up to the 80-degree walkable limit. Only wall contacts trigger stair probes.
- Set CAMP_CHECK_SLOPES_ONLY=1 with --self-test to check uphill, downhill, diagonal and cross-slope travel on five isolated ramps.

## Unreleased — Persistent local world

- Added shared zone snapshots under `user://world/zones`. WorldSave records authored actors by stable spawn ID and includes definitions for living debug spawns. Restoring a death does not repeat kill rewards or quest credit. Active-zone simulation resumes remaining timers. Unloaded zones pause.
- Persisted health, offsets, elevation, facing, patrol step and direction, wait time, respawn countdown, combat effects and tick progress, attack timers, practice protection and character-specific aggro. Restored debug mobs register with the renderer, combat engine and targeting system.
- Extended character saves with pet state, effects, periodic tick progress and cooldowns. Existing version 1 files default to empty values. Debug class changes clear these class-dependent states.
- CampCheckApp saves the world alongside the character at autosave, zone transitions and logout. Kills and debug spawns request a save within one second. Zone files use temporary writes, replacement and backup recovery. A failed recovery blocks overwriting that zone.
- Extended the opt-in headless debug check to reload an isolated zone snapshot and verify a pending death, a damaged debug mob, its effect and position, and removal after death.

## Unreleased — Target highlights and hotbar layouts

- F1 selects the player. Escape clears self-selection using the same rules as other targets. Empty target, target-of-target and extended target frames hide.
- Gameplay settings persist separate ring and outline colors, thickness, glow and relative-level coloring. Ring size scales with model height.
- Mouse clicks use a camera ray against animated NPC meshes and visible nameplates, stopping at zone geometry. Removed the old 95 m player-distance cutoff and fixed 72 px center test. Tab targeting is unchanged.
- ContentWorldRenderer.Targeting.cs uses a transparent selection mask on layer 20 to trace the outer silhouette, including animated wings. Line width and glow fall off beyond 10 m from the camera. Width is capped at 3.5% of projected character height. The mask stops rendering when the selection clears or ring mode is active.
- Corner drags now reflow the twelve hotbar slots. The icon slider changes size independently in five-pixel steps. HotbarSave.Columns defaults to twelve for older saves. Scale stores the preferred icon size relative to 65 pixels. New bars inherit both settings.

## Unreleased — Zone wall rendering follow-up

- Reverted the two-sided zone material change (`ef927cd`): opaque zone materials are single-sided again.
- Cells whose tier-0 bounds mix normal terrain with giant geometry (sky boxes, outside-wall backdrop triangles, or a triangle placed whole by the bake guard) now draw as one always-visible tier-0 mesh. Godot checks visibility ranges from the mesh AABB center, so giant geometry in the same cell could hide the whole cell from the ground.
- The converter now warns when a glTF primitive has no material, no readable POSITION, or no TEXCOORD_0. The default untextured material is now part of the material list instead of falling back to an anonymous material.
- Escape menu `Copy Diagnostics` adds a `=== ZONE RENDERING ===` section: zone bounds, material alpha/texture counts, textureless or non-opaque material names, oversized cell count, and each nearby cell's tier AABB size, distance to the camera, visibility range and whether the range hides it.
- The headless self-test adds an oversized-cell check (90 checks).

## Unreleased — Stitched terrain LODs

- Converter LOD meshes now pin every cell-border vertex at its tier-0 position, normal and UV in every tier. Neighboring cells keep the same border vertices, so cells at different LOD tiers meet without cracks or holes. Interior cluster vertices average UVs when the cluster stays inside one UV region and keep the first UV on UV seams.
- Vertices on open mesh edges (the zone rim and outside wall) also stay pinned in every tier. Decimation cannot move, merge or drop the zone outline, so far tiers keep the same boundary as tier 0 instead of opening gaps along the outside wall.
- Terrain LOD switches move out from 130 m / 360 m to 300 m / 800 m (`WorldSession.Lod1StartMeters` and `Lod2StartMeters`).
- Cache format is now version 3. `run.ps1` re-bakes after converter changes, and stale caches are treated as not converted so debug travel rebuilds them. The headless self-test checks that shared cell borders match in every tier pair (synthetic fixture: 2,244 edges, 0 mismatches) and that open-edge vertices survive in every tier (22,069 tier points, 0 missing).

## Unreleased — Combat practice, camera and zone materials

- F8 now has independent protection switches for the player and future debug spawns. Practice enemies retain HP while combat text, aggro and hit reactions continue. Player protection blocks direct and periodic damage. Turning debug mode off clears both switches and removes protection from existing spawns.
- Both mouse drags allow full vertical pitch. CameraRig preserves yaw at the poles and lets the existing zone collision ray pull the camera closer than the old 0.8 m minimum.
- TextureFactory disables direct specular highlights and sets specular reflectance to zero on opaque and cutout zone materials. Blended materials and equipment retain their previous shading.
- EqWeaponModels raises the shared blade rest direction by 30 degrees while preserving the outward lean and animated attachment.

## Unreleased — Debug controls and compact effect panels

- Added an Escape menu debug switch and F8 window. PlayerController supports adjustable speed and collision-aware flight with a 320 ms double-tap window for switching between flight and falling. Debug movement survives zone changes and resets on logout.
- Added searchable spawn and teleport lists. DebugWindow combines zone NPC definitions with local model files. DebugModelNames keeps model keys internal. Labels draw on the local manifest and [EQEmu NPC models](https://docs.eqemu.dev/server/npc/npc-models/). Some unidentified meshes use provisional descriptions. Debug enemies join ContentRuntime, combat, targeting and rendering without adding permanent zone spawns.
- CampCheckApp prepares uncached zones through the release converter before unloading the current world. Character changes reuse world loading and restore position. CharacterSave keeps per-class loadouts while sharing level, XP, currency and quests.
- Reduced the attack glow to a 3–5 unit shadow with 5.5–14% opacity. Kept the red outline. Removed player effect headings and sized the frames to active icons or measured names. Empty frames disappear.
- For a short headless check set CAMP_CHECK_COMBAT_ONLY=1 and CAMP_CHECK_DEBUG_TEST=1 with --self-test. This adds a cached-world debug window, flight toggle and spawn check to the combat and HUD checks.

## Unreleased — Player frame and combat targeting

- Slimmed the three resource bars from 29 to 18 design units, shortened the frame and added a circular mask to the optional portrait. Removed the bottom notification banner and its edit-mode entry. Floating combat text and NPC dialogue remain available.

- `Scripts/UI/PlayerFrame.cs` now supplies the player, target and target-of-target frames with centered resource text and three-unit gaps. Right-click options persist in separate sections of `user://player-frame.cfg`. Portraits render on demand. The red auto-attack outline takes precedence over the normal player border.
- `Scripts/UI/Hud.cs` uses the selected NPC's combat record to show whether it is attacking the player or a living pet. NPCs and pets expose HP only. `ExtendedTargets.cs` lists live, aggroed, non-charmed enemies and selects them by spawn ID. It scrolls after five rows.
- `Scripts/UI/EffectStrip.cs` separates player buffs and debuffs and lets each panel toggle names independently. The target strip keeps names hidden and follows the target frame above or below. Tooltip details come from the character sheet's effect descriptions and ability data.
- `Scripts/Game/GameplaySession.cs` ignores clicks that miss all candidates. Escape closes the front window before clearing a target. `Scripts/Game/Combat/CombatEngine.cs` tracks engagement separately from selection. Auto-attack waits for a valid target during combat and stops when the last enemy disengages. Q or F can stop it without a target.
- Setting `CAMP_CHECK_COMBAT_ONLY=1` with `--self-test` runs only the combat checks. They passed with zero failures. Player frame visuals await in-game review.
- The shared main-hand idle orientation in `Scripts/Player/EqWeaponModels.cs` was raised another 30 degrees after the December grip test. The numeric results below describe the earlier angle.

## 2026-12-21 — Character persistence, movable UI and animated equipment

This entry covers the changes since `923b036`. Start with `Scripts/App/CampCheckApp.cs` for the menu and world lifecycle, `Scripts/Game/GameplaySession.cs` for gameplay input and UI wiring, and `README.md` for controls and setup. Paths below are relative to `Scripts/` unless otherwise indicated.

### Character selection and persistence

- `UI/MainMenuScreen.cs` shows a single Create Character action on first launch. Returning players get a scrollable list with class icons, levels and zones. Selecting a row updates a full-body, rotatable, zoomable preview on the left. Enter World uses the selected save. Creation includes race, class, gender, face presets, deity, starting city, attributes and name validation.
- `Game/CharacterSave.cs` and `Game/Characters/CharacterState.cs` capture and restore the draft, level, XP, resources, currency, gear, bag, skills, learned abilities, hotbars, quest progress, zone and position. Each character has a GUID-named JSON file under `user://characters`. Normal play saves on entry, every 15 seconds, during travel and on normal exit. Exit to Character Select saves and returns to the roster.
- Existing files are replaced with a backup. Loading tries the corresponding `.json.bak` when the primary record is invalid. Keep version 1 compatibility with the old `Gems` array. If no hotbar data exists, valid legacy assignments seed the first bar.

### Windows, hotbars and HUD

- `UI/Folio.cs` and `UI/CourtTheme.cs` provide the dark panels, gold typography, icons, selection states and tooltips. Character, quest journal, spell book, creation, roster, settings and HUD screens use the updated styling. The character sheet includes an equipment preview, attributes, effects, bag and item details. The journal supports search, status and zone filters, tracking and copying details.
- `UI/FloatingPanel.cs` stores shared window positions and scales in `user://floating-panels.cfg`. `UI/WindowGesture.cs` handles background dragging, four-corner resizing and stacking. Position and dimensions snap to the five-unit edit grid. Interactive controls retain their own mouse behavior. Edit mode remains optional.
- E, V, J and M independently toggle the character sheet, spell book, journal and map. Multiple panels may stay open. Movement stays active while browsing. Focused text inputs consume typing, and clicking outside returns control to the game.
- `UI/SpellBookUI.cs` supports name, type, effect category, minimum and maximum level, sorting and unavailable entries. Tooltips follow the cursor. Drag learned entries directly to bars. The Spell Gems sidebar was removed.
- `UI/ActionBarUI.cs` manages 12-slot icon bars, cooldown state and hover details. Drag to move, swap or drop outside to remove. Right-click a filled slot to clear it. Right-click empty space or Shift + right-click a filled slot for bar settings. The last bar cannot be deleted. Page Up and Page Down switch the bar receiving number-key input.
- Compact has touching slots and temporary side space on unlocked hover. Default and Comfortable use five and fifteen design units of spacing respectively. New bars inherit size, spacing and position lock, with empty slots. A position lock still allows ability assignment. Bar layouts are saved per character, separately from shared window placement.

### Movement, models and combat

- `World/CameraRig.cs` and `Player/PlayerController.cs` support right-drag strafing with A/D, left-drag orbit, optional recentering on forward movement, and camera-directed running with both mouse buttons held in either order. The default animation multiplier is 1.90.
- `Player/ArmorTextures.cs`, `Player/PlayerEquipmentVisuals.cs` and `UI/Sheet/CharacterDollView.cs` apply equipment appearances to the character and lit previews. See [TEXTURES.md](TEXTURES.md) for the local asset pipeline. External asset packs, generated caches, character saves and screenshots are outside this change.
- `World/MobNearTemplate.cs` samples skinned geometry after the initial animation update and caches the standing height per template. The player, NPCs and near mobs apply the offset to the visual root. Collision stays unchanged. Headless runs skip the skin measurement. The adjustment runs once at spawn and does not continuously adapt to slopes.
- `Player/EqWeaponModels.cs` and `Player/EqWeaponGrip.cs` sample the idle animation's rotation tracks along the hand bone chain to calculate a fixed local socket offset. The Wood Elf's bind pose turned the sword sideways. Calibrating at idle keeps the blade angled forward and up even when equipping mid-swing. The hand bone drives position and rotation through attacks. Avoid overwriting the weapon's global basis each frame. The main-hand lookup prefers `r_point` and checks alternate hand bones. The doll uses the same attachment path.
- `World/ContentWorldRenderer.cs` and `World/MeleeSwing.cs` handle actor attack clips and a procedural swing for supported rigs lacking a usable attack. World teardown releases independent actor and player templates. `MobManager` owns the shared fallback.
- `World/CombatFeedback.cs` matches abilities against local spell data in `spells_us.txt`, `spellsnew.eff` and `spellsnew.edd`. It displays cast and impact effects and floating combat results. `Diagnostics/PerformanceTelemetry.cs` records frame timing, gameplay and actor update times and draw calls.

### Verification and follow-up

- From the project root, `.\run.cmd game` builds and launches the current local source. Prefer focused checks for routine changes. The developer requested fewer full visual runs and no further foot screenshots.
- For a screenshot-free swing check, set `$env:CAMP_CHECK_GRIP_TEST='1'`, run `.\run.cmd visual`, then clear the variable with `Remove-Item Env:CAMP_CHECK_GRIP_TEST`. This bypasses the full visual suite. Check the blade axis itself since the original rotation-only check missed a sideways sword. The Wood Elf Bard sword's idle direction in model space was (0.637, 0.765, 0.098), with +X forward and +Y up. Its blade swept 77.2 degrees with 0.00000 m socket drift and a stable local offset. Other weapon and race combinations remain unverified.
- Earlier visual runs exercised character selection, open windows, grid alignment, hotbar spacing, drag and drop, tooltips, combat effects and save/reload. A later run hit a timing-sensitive compact hover check. The harness now checks hover immediately after injecting motion. The complete suite has not been rerun after that change or the final weapon fix. Standard visual captures go to `BenchmarkResults/visual`.
- Last broad `.\run.cmd selftest` result was 79 passing checks and six failures. Investigate the Freeport Cleric guild spawn and NPC availability first. The remaining failures concern dialogue, quest acceptance, turn-in rewards, journal contents and the guild spell vendor. Earlier runs also reported resource leaks on shutdown. Confirm cleanup on a future full world transition test.
