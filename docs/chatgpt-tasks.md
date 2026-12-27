# Next tasks for ChatGPT

Six pieces of work to pick up next, chosen so that they do not collide with what Claude is building at the same time. Written 2026-12-27. Take them in order unless Paul names one.

If a task turns out to need a file listed as in progress elsewhere, leave that part out, finish the rest and tell Paul what is left. Pull before starting and before each commit, commit only your own files, and push each finished piece. When a task is done, take it out of the [roadmap](roadmap.md).

## New since your last work: rules for online play

The game is getting a headless server, so that a small group can play together. [Online play](online-play.md) has the plan. It changes how new code is written:

- Decide whether a thing belongs to the world or to one character, and do not mix them in one method.
- Never assume there is only one player. Take the character as a parameter.
- Keep state in plain classes that JSON can store, not in windows or scene nodes.
- Rules under `Scripts/Game` run without a window and raise events that windows listen to.
- One method makes each change to the world.
- Use stable ids, never list positions.
- No new static state about the current zone or character. New save fields are optional.

## EverQuest files you can read

Two EverQuest installs are on Paul's computer. Use either to fill gaps, including music and sounds:

- EverQuest Legends.
- TAKP/Project Quarm, in `C:\TAKPv22`.

Only read them. Do not change, move or delete anything in either, since the game loads some door models from the Quarm folder. Nothing extracted from them goes to GitHub.

## In progress elsewhere

Claude is changing these files now, so leave them alone:

- `Scripts/App`, `Scripts/Player`, `Scripts/Game/GameplaySession*.cs`, `CharacterSave.cs`, `WorldSave.cs`, `project.godot`, `*.cmd` and `tools/CampCheck.Converter` (online play, death, tracking)
- `Scripts/Game/Characters`, `Scripts/Game/Items/Inventory.cs`, `Loot.cs`, `Scripts/Game/Combat/CombatEngine*.cs` and `Abilities.cs` (death, experience, ability levels)
- `Scripts/World/EnvironmentBuilder.cs`, `WorldSession.cs` and anything about sky, light, fog, weather or time (day and night)
- Maps, the mini map, `Hud.cs`, the character select and create screens, and `EscapeMenuUI.cs`

## Tasks, in order

### 1. Tradeskill recipes and combines

- **What:** turn the recipe research into game data, and write the rules that decide whether a combine works, what it gives and whether the skill rises.
- **May touch:** new `tools/import-recipes.cjs`, new `Scripts/Game/Content/Recipes.json`, new folder `Scripts/Game/Tradeskills/`, new `Scripts/Diagnostics/TradeskillChecks.cs`.
- **Start from:** `docs/research/items/evidence/t-recipes.tsv` and `t-object.tsv` (forges, ovens and so on).
- **Must not touch:** inventory, saves or quests. The rules take a list of items and a skill value and return a result.
- **Leave for later:** the window, forges in the world, taking items out of bags, saving the skill, and the line in `CampCheckApp.cs` that starts the check.

### 2. Zone music

- **What:** play each zone's EverQuest music from the player's own files, fading in and out.
- **May touch:** new `Scripts/World/ZoneMusic.cs`, `tools/EqExtractor` for copying the music, and one line in the constructor of `Scripts/World/CombatSounds.cs` that adds it as a child.
- **Must not touch:** `GameplaySession.cs` or the settings menu. Use the existing Environment volume.
- **Leave for later:** a music slider, combat music, and wind, birds or other ambience that depends on night or weather.

### 3. Spell, song, footstep and level-up sounds

- **What:** play EverQuest's own sounds for these, where today only fighting, doors and water are heard.
- **May touch:** new `Scripts/World/SpellSounds.cs`, `Scripts/World/CombatSounds.cs`, `Scripts/World/ClassicSounds.cs`.
- **Must not touch:** the combat engine or the player controller. Listen to the events and read the values they already have.
- **Leave for later:** anything that would need a new event. Do this after task 2, not at the same time, since both use `CombatSounds.cs`.

### 4. Foraging and fishing tables

- **What:** turn the research into game data, with a method that says what one attempt finds in a zone at a given skill.
- **May touch:** new `tools/import-forage.cjs`, new `Scripts/Game/Content/Forage.json`, new `Scripts/Game/Tradeskills/Forage.cs`, and its own check file.
- **Start from:** `t-forage.tsv` and `t-fishing.tsv` in `docs/research/items/evidence/`.
- **Must not touch:** abilities, inventory or `GameplaySession`.
- **Leave for later:** the Forage and Fishing buttons, bait and poles, and finding water.

### 5. Real skill caps per class and level

- **What:** replace the simplified caps with EverQuest's caps for each class, skill and level.
- **May touch:** new `tools/import-skill-caps.cjs`, new `Scripts/Game/Content/SkillCaps.json`, and only the cap methods in `Scripts/Game/Combat/Skills.cs`.
- **Start from:** the skill caps in the TAKP database dump. `docs/research/zone-populations/tools/sources.json` says where it is.
- **Must not touch:** how fast skills rise, the value a new character starts with, the Track skill, or armor. Paul wants player armor to stay as strong as it is.
- **Paul's choice for Track (2026-12-27):** Rangers, Druids and Bards all track from level 1, up to 200, 125 and 100. The dump starts Druids at 20 and Bards at 35. Do not import that. `TrackingRules.cs` sets it.
- **Leave for later:** training with guild masters.

### 6. Kunark spawn research

- **What:** research spawns, timers, routes and rare creatures for the Kunark zones, one zone per commit, in the same form as the launch zones. This is the largest task and only writes documents and data.
- **May touch:** new folders under `docs/research/zone-populations/zones/`, and the index files there through their tools.
- **Start from:** `docs/research/zone-populations/later-zones.md`, `SCHEMA.md` and `tools/`. Launch zones show the wanted result.
- **Must not touch:** the 73 finished zones, or anything under `Scripts`.
- **Leave for later:** putting Kunark in the game. The zones stay closed.

## Looks separate, but is not

Bank, weight and item rules (saves and bags), pets, dodge and parry, ranged attacks, class abilities and early spells (combat engine), pathfinding, traps and boats (the server will own them), key rebinding (settings menu and player), zone ambience (day and night). Leave these until the work above is on `main`.
