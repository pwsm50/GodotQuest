# Expansions

The host of a server decides which expansions are open. A new server, and the private world of each computer, begins with the classic game.

## Opening one

- **Server:** the console shows the address of a settings page when it starts, `http://127.0.0.1:27961/`. Type `settings` to open it in a browser. It works on the server's own computer only. Check the boxes there, or type `expansions kunark`.
- **Private world:** "World Settings" on the first screen. On a server the button is only there for accounts that the host lets change the settings (`worldsettings <account> on`, or **Rights** in the control panel). The server checks the right with every change.
- Each expansion needs those before it. Checking one opens them too, and unchecking one closes the later ones.
- A change works at once for everybody and is kept. Doors and boats that an expansion adds to a zone appear the next time somebody enters it.
- Nobody is thrown out when an expansion closes. Those who are there can move around in it and leave.

## How it stays closed

- Zone lines, ships, spires, books, portal and group travel spells, item clicks, quest teleports, Gate, death, summoned corpses and the wormhole all ask the same question before anybody goes (`GameplaySession.WhyNotGo`). Spells into the Planes of Power also ask for [flags](planar-flags.md).
- Whoever is bound in a zone that has been closed again wakes up in their starting city. The bind point stays for when it opens.
- A server checks it again (`GameServer.WhyClosed`). It lets nobody into a closed zone, and keeps no save of a character who claims to be in one, unless they were there already.

## What each one opens

| Expansion | Ways in |
| --- | --- |
| Kunark | Ships from the Oasis of Marr and Butcherblock, by way of Timorous Deep |
| Velious | A ship from North Ro to the Iceclad Ocean, and another on to the mainland |
| Luclin | The spires in Greater Faydark, Toxxulia Forest, North Karana, The Burning Dreadlands and the Great Divide lead to the Nexus and back. Stay inside the circle for ten seconds |
| Planes of Power | The books of Knowledge in and around the cities |

| Expansion | People | Highest level | Spells |
| --- | --- | --- | --- |
| Classic | 12 races, 14 classes | 50 | 1,061 |
| Kunark | Iksar | 60 | 1,388 |
| Velious | | 60 | 1,488 |
| Luclin | Vah Shir, the Beastlord, halfling paladins and rangers, gnome paladins and shadow knights | 60 | 1,793 |
| Planes of Power | | 65 | 2,148 |

The zones have the creatures, merchants, loot and quests of [their own expansion](later-zones.md). Merchants of the old zones get 421 goods more in all, there are 271 recipes more, and quest scripts that wait for an expansion go on.

Spells are counted once for each class, with what came before. See [class spells](class-spells.md) and [skill caps](skill-caps.md).

A character of a race, class or level that has been closed again stays as it is. It can be played, but a server lets nobody new begin that way.

Each also brings its portal spells for druids and wizards. With everything open 174 of the 176 zones can be reached. [Sunset Home](sunset-home.md) is for game masters, and the Plane of War never opened.

## Where the game differs

- The portals of the Nexus opened every ten to fifteen minutes, and the way there needed a stone from the keeper. Here they open for whoever waits. Odus and Velious share a platform, one side each.
- No source says how Veksar was entered. Its exits come out around a sunken tomb in the Lake of Ill Omen, so the way in is inside that tomb.
- The classic zones keep their creatures and loot whatever is open, except that 39 [guards](guards.md) grow stronger and that the drops and creatures that [quests need](quests.md#what-quests-need) come with their expansion. Quest givers and things on the ground that came later appear when their expansion opens, and go when it closes.

- Vah Shir show cloth, leather, chain and plate, but no robes and helmets, because EverQuest has none for them ([details](equipment-looks.md)). Their eight faces each come with fur of its own.
- Beastlords call a tiger, wolf, alligator or bear, depending on their race. The wolf of an Iksar is an ordinary one.
- [Mounts](mounts.md) are sold in the Bazaar, and [players trade there](bazaar.md) on a server. The Planes of Power ask for [flags](planar-flags.md).

## Code and checks

- `ClassicCharacterData.Era` dates races, classes and their pairs. `ClassicLeveling.MaxLevel` follows the open expansion, and `LastLevel` is 65. `CharacterCreationRules.WhyClosed` says why somebody cannot begin.

- `Expansions.Open` is the last open expansion, 0 to 4, in the game as well as on the server. `Expansions.Changed` tells when it changes. The server keeps it in `server.json` and sends it at the login and with `Msg.Unlocked`. The private world keeps it in `expansions.json`.
- `HostPage` serves the settings page. It listens on the loopback address, answers only when it is addressed as this computer, and takes changes only from the page itself.
- `ZoneExits.IsOpen` closes the ways, `DoorDef.Present` hides what an expansion adds to an older zone, and `AbilityDef.IsOpen` holds back spells.
- `tools/spell-eras.cjs` dates spells by the client's own spell files of 2000 and 2001.
- `CAMP_CHECK_EXPANSIONS_ONLY=1` with `--self-test` checks which zones can be reached with each expansion, the window and the page. `pictures` instead of `1` saves pictures too.
- `CAMP_CHECK_PASSAGES=desertofro,nexus` with `--self-test` visits the spires and books of those zones with everything open, and every exit and arrival. It needs the real zones. With a display it saves a picture of each.
