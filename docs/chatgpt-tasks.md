# Tasks for ChatGPT

Work that can be done in Paul's local folder while Claude builds other parts. Written 2026-12-27. Paste the brief below, then name one task.

## Brief to paste

> You are working on the Godot 4.8 .NET (C#) game in `C:\Projects\GodotQuest`. Read `docs/chatgpt-tasks.md`, `docs/online-play.md` (section "Rules for new code"), `docs/roadmap.md` and the rules at the top of `TODO.md`. Then do the one task I name, following the habits and limits in `docs/chatgpt-tasks.md`. Do only that task. If it seems to need a file that is off limits, leave that part out, finish the rest, and tell me what is left.

## Habits

1. Work on `main`. No branches or pull requests.
2. Before starting, and again before every commit, run `git pull --rebase --autostash origin main`.
3. Commit small finished pieces and push at once. Stage your own files by name. Never use `git add -A`, `git add .`, `git commit -a`, `git stash drop`, `git reset --hard` or a forced push.
4. If a pull conflicts in a file you did not mean to change, run `git rebase --abort` and tell Paul. Do not guess.
5. Before pushing, run `dotnet build CampCheckGodot.csproj` and the self-test of the part you changed. Paul's `play.cmd` pulls `main`, so a broken build stops the game.
6. Do not reformat, rename or tidy code you are not changing.
7. Generated files are changed through their generator in `tools/`, never by hand.
8. Never commit anything extracted from EverQuest: no sounds, music, models, textures or icons.
9. Era: creatures, classes and skills as of March 2000. Items, quests and recipes up to Planes of Power. Name the source of every number, and say when it is a later source.
10. When done, add a page under `docs/reference/`, a short entry at the top of `CHANGELOG.md`, and take the item out of `docs/roadmap.md`. Do these three last, right after a pull, since everyone edits them.

## Rules for new code

From [online play](online-play.md), which has the full list:

- Decide whether a thing belongs to the world or to one character, and do not mix them in one method.
- Never assume there is only one player. Take the character as a parameter.
- Keep state in plain classes that JSON can store, not in windows or scene nodes.
- Rules under `Scripts/Game` run without a window and raise events that windows listen to.
- One method makes each change to the world.
- Use stable ids, never list positions.
- No new static state about the current zone or character. New save fields are optional.

## Off limits for now

Claude is changing these:

- `Scripts/App`, `Scripts/Player`, `Scripts/Game/GameplaySession*.cs`, `CharacterSave.cs`, `WorldSave.cs`, `project.godot`, `*.cmd` and `tools/CampCheck.Converter` (online play, death, tracking)
- `Scripts/Game/Characters`, `Scripts/Game/Items/Inventory.cs`, `Loot.cs`, `Scripts/Game/Combat/CombatEngine*.cs` and `Abilities.cs` (death, experience, ability levels)
- `Scripts/World/EnvironmentBuilder.cs`, `WorldSession.cs` and anything about sky, light, fog, weather or time (day and night)
- Maps, the mini map, `Hud.cs`, the character select and create screens, and `EscapeMenuUI.cs`

## Tasks, best first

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
- **Leave for later:** training with guild masters.

### 6. Kunark spawn research

- **What:** research spawns, timers, routes and rare creatures for the Kunark zones, one zone per commit, in the same form as the launch zones. This is the largest task and only writes documents and data.
- **May touch:** new folders under `docs/research/zone-populations/zones/`, and the index files there through their tools.
- **Start from:** `docs/research/zone-populations/later-zones.md`, `SCHEMA.md` and `tools/`. Launch zones show the wanted result.
- **Must not touch:** the 73 finished zones, or anything under `Scripts`.
- **Leave for later:** putting Kunark in the game. The zones stay closed.

## Looks separate, but is not

Bank, weight and item rules (saves and bags), pets, dodge and parry, ranged attacks, class abilities and early spells (combat engine), pathfinding, traps and boats (the server will own them), key rebinding (settings menu and player), zone ambience (day and night). Leave these until the work above is on `main`.
