# City guards

Code: `GuardBook.cs` (numbers), `ContentDefs.cs` (`IsAttackable`, `IsPeacefulGuard`), `GameplaySession.Pursuit.cs` (what they do). Data: `Guards.json`, written by `tools/build-guards.cjs`. Sources and every guard's numbers: [research](../research/guards/README.md).

## Fighting one

- Guards are creatures like any other: one press of attack, a spell or a pet starts the fight. Other peaceful [townspeople](factions.md) still take a second press.
- Area spells hit guards who stand in them, peaceful or not. Test players hold back an area spell that would.
- **Area songs of bards are the exception** (Paul, 2026-12-28): they pass over a guard who is not fighting the bard, the bard's group or raid, or a pet of theirs. A guard who fights an orc or a stranger is passed over too, because the song would turn it on the bard. The guard keeps its health, takes no effect and is not angered. This holds for each time a song sounds, by hand or from Melody, and also for Denon's Desperate Dirge, except for the guard it is aimed at. Songs aimed at a guard work as before. Code: `CombatEngine.Overlooks` and `FightsOurSide`. Online, the bard's game picks whom a song reaches, as with every spell, and goes by what the server says about whom the guard fights.
- Killing one gives experience, loot and the faction changes of its group. Friends within their watch distance help it.
- A guard with nothing against the player has a green name, with level and health. Tab picks it only when there is nothing else. It turns red once it hates or fights the player.
- Hailing a guard and handing it things work until it fights.
- What a guard kills still gives the player nothing, and stray creatures still cannot hurt one. See [combat](combat-movement.md).
- A guard that sleeps, is held or is charmed leaves intruders alone.

## Two versions

The patch of 12 May 2000, three weeks after Kunark, made the guards at city gates and newbie zones far stronger: level 50, about 32,000 hit points, hardly touched by magic. 39 guards have both versions. E`tru in Nektulos got the strong one later, and Kroon in Freeport only went from level 31 to 40.

- With only the classic game open they have the numbers of winter 1999/2000. From Kunark on they have the later ones, E`tru from Velious on.
- Living guards change at once when the host opens or closes an expansion, unless they are fighting.
- The two versions never share a level. The level therefore tells saves and other players' games which one it is.
- Guards in the cities of the old world come back after 6 minutes while only the classic game is open, and after the times of the spawn data later.

In a private world and on a server the time also passes while nobody is in the zone (`RestoreWorld` in `WorldSave.cs`).

## Guards who came later

Thirteen guards joined older zones with a later expansion. They stand there only while it is open:

- Velious: Shilster in North Karana.
- Luclin: Teridsan, Eridals, Walorinags, Gnoosals, Fefslan and Deisnak in the Commonlands, Yalroen, Beris and Sironan in the Qeynos Hills, Gregor in West Karana and Trooper Vaurk in the Lake of Ill Omen.
- Kunark: Clockwork VIIX in Ak'Anon.

Their places are not in the population files but with the [quests](quests.md): `QuestSupply.json` and `Scripts/Game/Quests/Data`. `Guards.json` makes them guards there too. `CAMP_CHECK_QUESTS_ONLY=later:<zone>` checks it, alone and on a server.

## Rebuilding

`node tools/build-guards.cjs <dump folder>` after `build-populations.cjs`, `import-quests.cjs` and `build-quest-supply.cjs`, with the same dump folder. It prints how many guards of each sort it found and where the lists and the database still disagree. A guard with an unusual title needs a line in `TITLES`.

## Gaps

- Creatures have no health regeneration, so a guard left alone keeps its wounds.
- TAKP's special attacks and "good healing" of the gate guards are not known beyond what [mob classes](mob-classes.md) has.
- Velious, Luclin and Planes of Power guards rest on TAKP alone. No list of the time was found.

## Tests

`CAMP_CHECK_FACTION_ONLY=1` checks the numbers and that every guard can be fought, a zone code instead of `1` fights one there. `CAMP_CHECK_ONLINE_ONLY=1` does it on a server. `CAMP_CHECK_ONLINE_ONLY=songguards` sings beside one on a server, and `CAMP_CHECK_SPELLS_ONLY=1` tries every area song. `CAMP_CHECK_HEIGHTS=zone,zone` kills every guard of a zone and looks whether all have a place and are back a day later.
