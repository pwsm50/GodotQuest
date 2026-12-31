# CampCheck — EverQuest Godot Port (Classic Gameplay Slice)

**Looking for work to pick up?** See the [to-do list](TODO.md) for known gaps and the working rules for AI assistants. The [roadmap](docs/roadmap.md) compares the whole game with EverQuest and proposes an order of work.

Type **/** to browse commands. Use **↑/↓** to highlight and **Tab** or a click to complete. Press **L** or type **/macros** to create a sequence and drag its saved name onto a hotbar. See [macro examples and controls](docs/reference/chat-and-reports.md#macros).

Drag any edge or corner of an unlocked hotbar or chat panel. Hotbars snap to the five-pixel grid as you drag and fit snugly around the icons on release. Chat panels snap to the grid on release. A hotbar wraps its twelve fixed-size icons to fit the width. Drag vertically to choose a row count. Right-click the bar background to change icon size.

Press **Enter** or **/** for chat. Target an NPC and use `/moblog [optional note]` to append a report. `/moblogclear` archives the current reports. `/logs` shows the active files. See [chat commands and mob reports](docs/reference/chat-and-reports.md).

Merchants sell their classic stock ([merchants](docs/reference/merchants.md)). Every creature drops its own classic loot. See [loot tables](docs/reference/loot-tables.md) for the source and gaps, and [loot by zone](docs/research/loot/README.md) for the chances.

See [quests](docs/reference/quests.md) for how talking, turn-ins and the journal work, where the scripts come from and what is missing.

See [time, weather and zone moods](docs/reference/sky-and-weather.md) for the clock, day and night, rain and snow, and the light of each zone.

See [experience and death](docs/reference/experience-and-death.md) for how fast you level, what a death costs and how to get your things back.

See the [bestiary](docs/reference/bestiary.md) for the book of all creatures: where they come up, who takes their place, what they drop.

See [factions](docs/reference/factions.md) for how guards, merchants and creatures judge you, and [guards](docs/reference/guards.md) for fighting the city guards.

See [zone populations](docs/reference/zone-populations.md) for the spawns, timers and routes of the launch zones.

See [shadowmen](docs/reference/shadowmen.md) for their ghostly look and what they hold.
See [ghost look](docs/reference/ghost-look.md) for how players look under invisibility.

See the [Greater Faydark population handoff](docs/reference/gfaydark-population.md) for sources, import steps, geometry checks and remaining work.

See the [changelog and developer handoff](CHANGELOG.md) for recent changes, code locations, save compatibility and outstanding checks.

Godot **4.8 .NET (C#)** port of EverQuest. The Phase 0 performance gate passed on the real PC (`avgFps 311.58`, `low1Fps 90.03`, `loadSeconds 1.963` at 3440×1440 on an RTX 3070 Laptop with 500 mobs).

Run `.\run.cmd game` to build and play. Create a character or choose a saved character and press **Enter World**. New characters start at their guild hall. **Escape → Exit to Character Select** saves and returns to the roster. Character select shows each character where they logged out; drag to look around and scroll to zoom. See [character select](docs/reference/character-select.md).

Normal gameplay writes one local JSON file per character in Godot’s `user://characters` folder on entry, every 15 seconds, during travel and on normal exit. The previous revision is kept as a `.bak` file. Characters created before saving was added cannot be recovered from earlier sessions. Test and skip-menu runs bypass the roster.

Press **V** for the spellbook. Search by name, set minimum and maximum levels and combine a type with an effect category. Drag a learned entry directly onto any hotbar slot. Hover over its icon to see details and click to cast. The first bar starts with your learned abilities. Returning characters keep their previous spell gem assignments on the first bar.

Right-click an icon to clear it. Drag an icon to move it between slots or hotbars, swap it with another icon, or drop it outside the bars to remove it. Right-click an empty slot or the bar background to open hotbar settings. **Shift + right-click** opens settings on a filled slot without clearing it.

Choose **Compact** for touching icons, **Default** for narrow gaps or **Comfortable** for wider spacing. Hover over an unlocked compact bar to reveal extra background on both ends for moving and resizing. New bars inherit the original bar's spacing, size and position lock, with empty slots. The last bar cannot be deleted. Hotbars save with your character.

Drag the background of a window or hotbar to move it and drag any corner to resize. Both position and size snap to the five-unit edit grid. Empty slots also work for moving a bar. The character sheet, spell book, journal and map can stay open together. Click a window to bring it forward. Window placements are shared across characters. Movement continues while windows are open. Click outside a text field to return keyboard input to the game.

Shift-click gear on the character sheet to put it in the bag, or an item in the bag to equip it. Right-click an item to open it in its own window.

In character creation and on the **E** character sheet, drag the doll to rotate it and scroll over it to zoom to the face. Hover over equipment or spellbook rows for details. Press **J** to search the journal by quest, giver or zone. Tracked quests are listed below the minimap with what each still needs. Copy details puts the selected quest on the clipboard.

The visual test checks the spellbook filters, cursor tooltip placement and an isolated character save and reload. It previews both doll cameras and fills the test journal with local quests. Its combat image uses staged text and a song effect on a skeleton to check visibility.

This slice includes the following features.

- classic EverQuest character creation: race, class (valid classic combos), gender, face, deity, name, and 20 bonus attribute points. Race and class choices appear to the left of the central preview with starting details on the right
- per-race starting zone and per-class guild hall spawn (with a notice and fallback zone when the start zone is not converted yet)
- third-person avatar with race height at the scale of the zone, fixed facing while running, and full animation-state hooks (idle, walk, run, jump, swim, sit, crouch, cast, instrument, attack, damage, death, etc.)
- classic HUD, target frame, spell/ability action bar (12 slots per bar), character sheet (E), quest journal (J), Escape menu with tabbed options and debug tools, and editable UI layout (K)
- researched zone population: NPCs, roaming mobs, dialogs (H), quests, zone lines, guild halls and spell merchants
- classic combat: spells, songs/instruments, pets, buffs/debuffs, abilities, auto-attack, smart Tab targeting and click targeting
- classic XP curve and levels 1–50, spells that come with the level up to 20 and from scrolls after that, skills that rise with use, guild masters, about 2,700 items and 42 full 16-slot gear sets
- weapon mesh and armor tint/texture appearance driven by equipped items (procedural weapon fallback when item meshes are absent locally)

The Phase 0 benchmark scene is unchanged and still runs with `.\run.cmd` (camera-only, no player). **Old caches must be re-baked once** after pulling this version because the zone scale rule changed (see below).

No EverQuest assets are in this repository. Assets and caches stay local and disposable.

---

## Requirements

| Item | Needed |
| --- | --- |
| OS for the real gate | Windows 10/11 x64 with a Vulkan-capable GPU (Forward+) |
| Engine | **Godot 4.8 .NET** (`Godot_v4.8-stable_mono_win64.zip`) |
| SDK | **.NET 10 SDK** (Godot 4.8 targets `net10.0`) |
| Git | **Git for Windows** on `PATH` (used by `.\play.cmd` to get the latest code) |
| Local EQ assets | Output of [the extractor](docs/reference/eq-extractor.md) in `eq-files\eq-assets`, which Git and Godot ignore, or in `%APPDATA%\CampCheck\eq-assets`: see [where the files are](docs/reference/packaging.md#where-the-files-are) (override with `CAMPCHECK_EQ_ASSETS` or `-Assets`) |
| Cache | `eq-files\godot-cache`, always beside the default `eq-assets` (override with `CAMPCHECK_GODOT_CACHE` or `-Cache`), safe to delete any time |

---

**Escape → Settings → Gameplay** includes the 1.90× walk/run default and optional camera recentering. After a left drag, release the mouse and move forward to return behind the character. This option defaults to off. See [the texture guide](TEXTURES.md) for equipment appearance.

## Quick start: one script

After local changes, close the previous game and run this single command in PowerShell at the repository root:

```powershell
.\run.cmd game
```

It builds both projects, refreshes the zone cache when needed and starts the latest local version, including uncommitted edits. No GitHub connection or separate build step is required.

To also pull updates from GitHub before launching, use:

```powershell
.\play.cmd
```

`play.cmd` checks that the repository is on `main`, runs `git pull --ff-only origin main`, then starts `run.cmd game`. If the update or the game fails, it shows the reason and waits for a key press. Extra options go to `run.ps1`, for example `.\play.cmd -Mobs 200`. `.\play.cmd -Private` adds **This Computer** (the private world) and **Another Server** (by address) to the login page, for development.

`panel.cmd` opens the [control panel](docs/reference/control-panel.md) of the hosted server.

To run the benchmark gate instead:

```powershell
.\run.cmd
```

No arguments needed. `run.cmd` checks .NET 10, finds your Godot 4.8 .NET `.exe` (Downloads, `C:\Tools`, `PATH`, or a saved path), builds both projects, bakes **Greater Faydark** (`gfaydark`) with mob `hum` when the cache is missing or stale, runs the benchmark, and prints a PASS/FAIL summary.

| Command | What it does |
| --- | --- |
| `.\play.cmd` | Get the latest `main` from GitHub, then play the game |
| `new-computer.cmd` | Set up another computer to play from this project, see [new computer](docs/reference/new-computer.md) |
| `.\package.cmd` | Make the setup file for other computers, see [packaging](docs/reference/packaging.md) |
| `.\server.cmd` | Get the latest `main` from GitHub, then run a server for online play. See [host a server and play together](docs/hosting.md) |
| `.\server-files.cmd` | Gather the zone files that a server on another computer needs. See [online play](docs/hosting.md#1-set-up-the-server) |
| `.\run.cmd` | Benchmark (the gate): 3440×1440, 500 mobs, vsync off, shadows on, 20 s sample, then summary |
| `.\run.cmd game` | Play the game (character select or creation → world; see Controls below) |
| `.\run.cmd visual` | Open Godot, capture the title and creation screens, load a Wood Elf Bard, capture gameplay, settings, two gear sets and a skeleton attack when present, then exit. Review the PNGs in `BenchmarkResults/visual/`. This skips character submission and does not compare images automatically. |
| `.\run.cmd all` | Headless self-test, then benchmark |
| `.\run.cmd selftest` | Headless self-test only (no real FPS/load measurement) |
| `.\run.cmd bake` | Re-run the zone converter only |

Options (named parameters work after the mode):

```powershell
.\run.cmd game -Zone gfaydark -Mob hum -Mobs 500
.\run.cmd -Rebake            # force a zone re-bake before the benchmark
.\run.cmd benchmark -NoQuit  # keep the benchmark window open after the report
.\run.cmd -Godot "C:\path\to\Godot_v4.8-stable_mono_win64.exe"
.\run.cmd -Assets "D:\eq-assets" -Cache "D:\campcheck-cache"
```

How the script decides to re-bake: it reuses `<cache>\<zone>\zone.json` unless it is missing, `-Rebake` is set, a file under `tools\CampCheck.Converter` or `Shared` is newer, or your `manifest.json` / `world\world-manifest.json` is newer. The first run after pulling converter changes re-bakes once.

The script remembers the Godot path it found in `%LOCALAPPDATA%\CampCheck\godot-path.txt`. If auto-detect fails, pass `-Godot` once with the `.exe` path. When a `_console.exe` sits next to the selected `.exe`, the script uses it so console output is visible.

---

## World saves

All characters in the local roster share one world. Each visited zone has a save in `user://world/zones`, separate from the rebuildable terrain cache. To back up a game, keep that folder and `user://characters` together. Existing characters work without migration. Previously discarded world changes cannot be recovered.

- Returning to a zone restores NPC health, facing, patrol progress, beneficial effects and remaining respawn time. Respawn timers go on while the zone is unloaded and while the game is closed, as on a server. Private copies are the exception: nothing comes back there.
- Zoning or logging out clears player and pet aggro. Pursuers run back to their posts or the point where they left their patrol. Time away counts toward the return. Old saves without a patrol break point use the saved waypoint. Returning mobs ignore proximity until they get home, but a fresh attack can engage them.
- Living debug spawns persist, including their practice protection. Killing one removes it permanently. Turn debug mode on and then off to clear protection in the current zone.
- Quests, character stats, inventory, personal effects, ability cooldowns and summoned pets belong to the character. Aggro does not transfer to another character. Selecting targets, casting and auto-attacking are manual actions on login.
- The game saves every 15 seconds, within a second of a kill or debug spawn, and on travel, character selection or normal exit. Each zone keeps its previous file as a backup. Tests and benchmarks do not write to the live world.

## Debug controls

Start with `.\run.cmd game`. Open **Esc → Debug mode** and resume. **F8** hides or shows the movable window. Hiding it keeps debug movement active. Turn debug mode off in the Escape menu to restore normal movement.
- **F12** detaches the camera and shows what the main one skips. See [the detached camera](docs/reference/detached-camera.md).

With debug mode enabled, target a living attackable mob and enter `/kill`. This bypasses practice protection for one hit. The usual XP, quest credit, loot tables, party rules, corpse and respawn logic apply. Summoned enemy pets still grant no reward.

- Flight starts enabled. Both player and camera pass through terrain and buildings while flying. Hold Space to rise or Shift to descend. Double-tap Space to drop or resume flying. Return to open space before dropping to restore normal collision. Speed applies both on the ground and in flight, from 1 to 150 m/s.
- Under **F8 → Placeholders**, search the current zone by the desired mob's name. Select a row to preview the live count, then choose **Kill all placeholders** for one pass with normal kill rewards. Use **Teleport** first for another zone. The search uses weighted spawn slots, timed sets and direct death triggers. Other named mobs sharing the same slots can be placeholders. The selected name is spared. Respawn timers, time windows and spawn chances still apply.
- Under **F8 → Creatures**, search every creature by name or zone, including later zones' quest creatures, set an amount and choose **Summon ahead**. It is the real one, with its own level, spells, faction, experience and loot. In chat, use `/summonmob name [count]`. See [summoning creatures](docs/reference/summoning-creatures.md).
- `/repop` brings back every dead creature of the zone at once. See [the details](docs/reference/summoning-creatures.md#bringing-back-a-whole-zone).
- Under **F8 → Models**, search every model for a plain test enemy without rewards of its own. Choose **Next appearance** if multiple models share a name, and **Spawn model** to put it five meters ahead.
- Race, class and face changes **save to the current character** when you choose **Apply character**. Options follow character creation rules. A new class gets starter gear. Returning to a class restores its bag, equipment, skills, abilities and hotbars.
- Under **F8 → Give items**, search every item by name, set an amount and double-click a row or choose **Give item**. In chat, use `/give item name [count]`. Items that share a name show their id in brackets. The inventory takes what fits.
- Search for a zone and double-click or choose **Teleport**. The first visit builds missing cache data from local assets. Wait for preparation to finish. Returning to a visited zone reloads its saved population.

## Manual commands (reference)

Set your engine path once (the `.exe` inside the unzipped `Godot_v4.8-stable_mono_win64` folder; add `_console` before `.exe` to see terminal output):

```powershell
$godot = "C:\Tools\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64_console.exe"
```

### Build

```powershell
dotnet build tools/CampCheck.Converter/CampCheck.Converter.csproj -c Release
dotnet build CampCheckGodot.csproj -c Debug
```

If Godot asks for imports on first open, run `& $godot --headless --path . --import` once.

### Bake one zone (local, offline)

```powershell
# See what the extractor wrote to your local asset folder
dotnet run --project tools/CampCheck.Converter -c Release -- --list

# Bake Greater Faydark with the default mob (race "hum")
dotnet run --project tools/CampCheck.Converter -c Release -- --zone gfaydark --mob hum
```

- If you omit `--zone` and several zones exist, the converter lists them and prompts. `--zone auto` picks the first sorted zone.
- Default mob is race `hum`; override with `--mob <code>` (or `--mob auto` for first available).
- Default unit scale is the canonical zone scale **3.048 m per raw extractor scene unit** (`docs/reference/race-heights.md`); override with `--scale <m/unit>`. Characters and NPCs use the same units (`docs/reference/model-sizes.md`): Wood Elf 2.05 m, Human 2.45 m, Ogre 3.68 m, Gnome 1.23 m. Caches baked with the old 1.8 m rule must be re-baked (`run.ps1` detects converter source changes and re-bakes).
- The converter rewrites `<cache>/<zone>/` from scratch, writes `zone.json`, `cells/cell_x_z.bin`, `collision.bin`, `map.bin`, `mob_far.bin`, `textures/<hash>.rgba`, and records the zone in `<cache>/last_zone.txt`.
- Converter options: `--assets`, `--cache`, `--zone`, `--mob`, `--cell-size` (64), `--scale`, `--max-texture` (1024), `--list`, `--verbose`, `--help`.
- `--icons` copies the spell and item icons from the EverQuest install (`--eq <folder>` to point at another one) into `<assets>\icons` and stops. `run.ps1` does this when they are missing. See `docs/reference/icons.md`.
- `--loading-art` puts the painting behind the loading screen together from the EverQuest login screen files and writes `<assets>\screens\loading.png`. `run.ps1` does this when it is missing. Without it the loading screen has a plain background.
- `--class-art` copies the moving class images from the EverQuest install into `<assets>\classes`. `run.ps1` does this when they are missing.
- `--fur-armor` copies the armor of the Vah Shir next to their fur textures. `run.ps1` does this when it is missing.

### Play the interactive slice

```powershell
& $godot --path . res://Scenes/Main.tscn
# or simply: & $godot --path .
```

EQ asset audit (no EQ files are stored in the repo; they are read at runtime from `eq-files\eq-assets`):

```powershell
# from the repo root, with the Godot 4.8 .NET editor binary on PATH or in tools\
& $godot --headless --path . -- --asset-audit
# optional explicit folders:
& $godot --headless --path . -- --asset-audit --assets eq-files\eq-assets --cache eq-files\godot-cache
```

Or from Windows with the helper script: `.\play.cmd asset-audit` (pulls main, then runs the audit) or `.\run.cmd asset-audit` without a pull.

The audit counts races, mobs, zones, equipment and spell files, checks playable male/female race glTFs, armor/face textures and every glTF image/buffer URI, then writes `<cache>\asset-audit.txt`. Send that file back.

Controls (Escape, Controls changes any key, see [keys and views](docs/reference/controls.md). Windows keep their places on every screen, see [window layout](docs/reference/window-layout.md). Settings never change by themselves, see [settings](docs/reference/settings.md). Settings, Themes changes how all of them look, see [themes](docs/reference/ui-themes.md)):

| Key | Action |
| --- | --- |
| **W** / **S** | Walk forward / back along your character's facing |
| **A** / **D** | Turn the character and the camera together (only the character while left mouse is held). Escape, Controls, Turn Radius sets how tightly |
| **Right mouse or Ctrl + A / D** | Strafe left / right |
| **Left + right mouse held** | Run along the camera heading, in either button order |
| **Right-drag** | Turn the camera and snap the character forward to match the camera; cursor hides and returns to its start point on release |
| **Left-drag** | Turn only the camera, not the character; cursor hides and returns to its start point on release |
| **Space** / **Shift** | Jump / walk (the Fall animation shows only after a drop of about 2 m below the jump apex) |
| **Wheel** | Zoom camera, all the way in for first person |
| **F9** | First-person view on or off |
| **Tab** / **left click** | Smart target (front cone, not through walls, nearest hostile first, falls back to nearby NPCs); click a model or click empty ground to clear |
| **Q** or **F** | Start auto-attack on a nearby hostile target or stop it even without a target |
| **H** | Talk to the targeted NPC (opens the dialog window; the window fits its content, with the responses under the NPC text; number keys 1–9 select) |
| **1–0, -, =** / **PageUp/PageDown** | Use ability slot / switch the keyboard to another hotbar |
| **E** | Character sheet with attributes, modifier tooltips, equipment slots and 3D doll |
| **B** | Open or close every bag in the inventory |
| **V** | Scrollable class spellbook with drag-to-hotbar assignment, optional locked entries, sorting and filters for name, type, level range and category (Buffs, Direct Damage, DoT, HoT, Heal, Debuff, Crowd Control, Pet, Utility, Song) |
| **U** | Use the nearest door or lever |
| **Y** | Bestiary: every creature of every zone. `/bestiary` opens it at your target, `/bestiary name` searches |
| **I** | Lockouts: when you may fight raid bosses in private again |
| **R** | Answers whoever sent you the last tell |
| **Alt+R** | Factions: how each regards you, what changed last, and which one your target belongs to |
| **J** | Quest journal |
| **G** | Guild window, on a server |
| **M** | World map (Esc closes) |
| **K** | Toggle UI edit mode (move/resize on a 5 unit grid, lock, hide, reset; saved to `ui/<character>`) |
| **Escape** | Close the front window, then clear the selected target, then open the Escape menu on successive presses |
| **X** / **Z** | Sit / crouch |

Clicking empty ground keeps your target. Auto-attack stays armed while an enemy remains engaged. If your target dies or you clear it, select another enemy to resume swinging. A pulsing red outline around your player frame indicates that auto-attack is on.

The player frame shows name, HP, mana and stamina. Right-click it to toggle the portrait, background and border independently. Drag its background to move it or a corner to resize it. The red combat indicator remains visible even if you hide the normal border.

The target and target-of-target frames use the same design. NPCs and pets show HP. The target frame shows the level of the target in its con color, against your own level. The name of every creature over its head always has its con color. Names of players, their pets and test players have their own colors. When an enemy is fighting you, its target frame shows your resources. Click an enemy in Extended Targets to select it. The list follows live aggro, including enemies currently fighting your pet.

Right-click Buffs or Debuffs to switch that panel between icons with timers and named rows. Hover an icon for details. Right-click the main target frame to place its small effects above or below the frame. These icons always show timers without names. Each panel can be moved and resized independently.

The HUD also includes a target frame, action bars, NPC dialogue, performance strip, minimap and world map. Escape → Controls lists controls. Escape → Debug Tools provides level and gear presets. Benchmark mode retains the benchmark layout.

Other runtime options go after `--`, e.g. `& $godot --path . -- --mobs 400 --near 12 --zone gfaydark --help`. Use `--skip-menu` to skip character creation with a default Wood Elf Warrior for quick testing.

### Run the benchmark (the real gate)

```powershell
& $godot --path . res://Scenes/Benchmark.tscn -- --mobs 500 --vsync off --shadows on
```

The benchmark scene always runs the heavy scene without the player (it stays camera-only and deterministic). Defaults:

- 3440×1440 **borderless windowed** (`--fullscreen` uses fullscreen instead), Forward+, MSAA/FXAA/TAA off
- **vsync off**, shadows on, anisotropic 4×, 2048 directional shadow with 2 splits
- **500 mobs**: up to 16 nearest skinned mob animations within 85 m, the rest in one far `MultiMesh`
- deterministic fixed orbit camera (32 s period, 60 m from the zone focus, 0.36 rad elevation), no input read during the run
- 2.5 s warmup, 20 s sampling, then prints the result and quits after 5 s (`--no-quit` keeps the window open)
- prints `BENCHMARK_RESULT <json>` and writes `<cache>/benchmark.json` (or `--report <file>`, plus a copy in the cache)

**Gate (all three must hold):**

| Metric | Pass |
| --- | --- |
| `avgFps` | ≥ 60.0 |
| `loadSeconds` | ≤ 5.0 |
| actual window | at least 3440×1440 (`resolutionMatched`) |

- `avgFps` = counted rendered frames / sampling seconds on the real renderer (no synthetic timer).
- `low1Fps` = 1000 / mean frame time of the slowest 1% frames.
- `loadSeconds` = from engine start to the first fully ready presented frame (includes engine boot, cache read, mesh/texture upload and first draw).
- `loadWorkSeconds`, `cacheReadMs`, `meshBuildMs`, `nearMobLoadMs` are reported separately for diagnosis.
- `passed` is `true` only when `avgFps >= 60`, `loadSeconds <= 5`, and the window is at least 3440×1440, so a smaller monitor cannot pass by accident.
- The process exits with code `0` when the benchmark finishes even if `passed` is `false`; read `passed` in the JSON or the printed `BENCHMARK_RESULT`.
- The report also records the actual window size, GPU/vendor/API, renderer, OS, Godot version, zone/mob/cell/triangle counts, zone size, material count, texture/fallback counts, near-mob template height and scale, and average draw calls/primitives.

Useful overrides: `--duration <s>`, `--warmup <s>`, `--near <0..64>`, `--near-distance <m>`, `--mobs <1..500>`, `--zone`, `--cache`, `--assets`, `--fullscreen`, `--no-quit`, `--report <file>`. `-- --help` lists everything. `Main.tscn` also accepts `--benchmark`.

Use the defaults above for an official result; keep the 20 s sample. VSync-on runs are capped by the display and are not gate runs.

### Headless self-test (no GPU needed)

```powershell
& $godot --headless --log-file "$env:TEMP\my-check.log" --path . -- --self-test --mobs 500
```

It loads the last baked zone (or pass `--zone`, `--cache`, `--assets`) and checks: cache format and metadata, canonical zone scale, cell count, LOD nodes and triangle totals, stitched cell borders across LOD tiers, open-edge LOD outline retention, collision face count, map grid + uploaded map texture, texture decode count (0 fallbacks), mob count, far `MultiMesh` preallocation, near/far split, near `AnimationPlayer` playback, a deterministic 180-tick simulation comparison, live simulation ticking, HUD minimap/world-map toggle, the player controller (spawn settles on collision, WASD run, facing matches run direction, jump/land, 0.30 m step-up, fall rescue, Shift walk, camera follow and map marker), and a few pumped frames through `session.Process`. It then runs the character/item/combat/world-content self-checks and a full headless gameplay session with a Human Cleric draft: main menu draft, guild-hall spawn, 12 registered UI edit panels, Tab targeting + ring, H dialog + options-left, quest accept/kill/turn-in rewards, journal, character sheet, Escape options/debug level/gear, action bar, and a vendor scroll purchase.

Checks have a folder of their own for everything that belongs to a player, in `%TEMP%\camp-check-runs`, and remove it at the end (`Scripts/Game/UserFolder.cs`). New code must take such paths from `UserFolder`, never from `user://`. The engine's log is opened before our code runs, so give every check one of its own: `--log-file "$env:TEMP\my-check.log"` before the `--`. On a computer where somebody plays, a check without it stops at once. Never run a check while somebody plays.

Checks make no sound: `--self-test`, `--visual-test` and every run with a `CAMP_CHECK_` variable are silent, because somebody may be using the computer. `CAMP_CHECK_SOUND=1` brings the sound back. On Windows they also run at low priority, except the benchmark and `CAMP_CHECK_OFFSCREEN=full`, which take times.

It prints `SELF_TEST_OK checks=N` and exits `0`, or `SELF_TEST_FAILED` and exits `1`. It does **not** measure real FPS or load time.

### Test copies: keep them small and take them away

A test in its own copy of the game needs neither the research data (about 330 MB) nor its own zone cache (40 to 130 MB for each zone). In Git Bash, in an empty scratch folder:

```bash
git clone --no-checkout --reference /c/Projects/GodotQuest https://github.com/pwsm50/GodotQuest.git gq && cd gq
printf '/*\n!/docs/research/*\n/docs/research/zone-lines/\n' | git sparse-checkout set --no-cone --stdin
git checkout main
```

- Leave `--assets` and `--cache` away. A copy without files of its own reads those of the main project through `%APPDATA%\CampCheck`, see [where the files are](docs/reference/packaging.md#where-the-files-are). Only a change to `tools/CampCheck.Converter` or `Shared` needs a cache of its own, and then only for the zones under test.
- To compare with an older version, use the same copy, or remove the second one right after.
- When the work is pushed, run `node tools/clean-temp.cjs --mine <scratch folder> --delete`. It removes game copies, zone caches and test profiles there, and keeps a copy with changes, stashes or commits that are not on `main`, and files it does not recognise.
- `node tools/clean-temp.cjs` lists what is left in the whole Temp folder and has not changed for 12 hours. Add `--delete` to remove it.

### Synthetic fixture smoke test (optional, works without EQ assets)

Synthetic geometry only, no EverQuest data. Useful for CI or before your extractor is ready.

```powershell
python tools/dev/make_test_fixture.py "$env:TEMP\campcheck-fixture\assets"
dotnet run --project tools/CampCheck.Converter -c Release -- --assets "$env:TEMP\campcheck-fixture\assets" --cache "$env:TEMP\campcheck-fixture\cache" --zone testzone --mob hum
& $godot --headless --log-file "$env:TEMP\my-check.log" --path . -- --self-test --zone testzone --cache "$env:TEMP\campcheck-fixture\cache" --assets "$env:TEMP\campcheck-fixture\assets" --mobs 500
```

---

## What the slice contains

**Converter + shared core (`tools/CampCheck.Converter`, `Shared/`)** — standalone .NET 10 console app; pure C# shared with the game.

- zone glTF split into 64 m XZ cells with three LOD tiers (vertex-clustering LOD; cell-border vertices and open mesh edges such as the zone rim/outside wall stay pinned in every tier, so neighboring cells stitch together and far tiers keep the tier-0 outline; runtime switches at 300 m and 800 m; a cell keeps fewer tiers if reduction is not possible)
- collision from the extractor's `_col.obj` (falls back to zone tier 0 triangles if missing)
- baked top-down shaded map + float height grid, zone focus selected from the largest flat walkable area
- one mob glTF baked into a far LOD (target ≈288 triangles, few material surfaces) plus raw RGBA textures and metadata
- baked cell/Far-mob indices keep **glTF winding** (counter-clockwise front faces); the runtime reverses each triangle when it builds the Godot `ArrayMesh`, because Godot expects clockwise front faces for single-sided surfaces. Collision and the map are unaffected.

**Runtime (`Scripts/`, `Scenes/`, `Shaders/`)** — Godot 4.8 .NET / C#.

- **Load:** cache reads, texture decode and mesh building run on worker threads while the loading screen is visible; the near mob glTF is imported once with `GltfDocument` and its `PackedScene` is cached under `user://mob_near_cache` (delete that folder to force a re-import).
- **Player (`Scripts/Player/PlayerController.cs`):** interactive sessions create a character from the confirmed draft, load the race model from the local EQ asset index when present (otherwise the zone mob template), and scale it to the race's classic height (Wood Elf 1.80 m, Human 2.16 m, Ogre 3.24 m, Gnome 1.08 m via `SetVisualHeightMeters`). The capsule `CharacterBody3D` moves on baked triangle collision at the character's run speed (base 5.6 m/s, walk scales proportionally), jumps, steps up lips, falls with gravity, rescues to the last safe ground, and faces its velocity direction (model facing offset fixed: run facing dot = 1.000). It exposes 28 animation states (idle, walk, run, jump/fall, swim, sit, crouch, cast, instrument percussion/stringed/brass, attack, damage, death, etc.) mapped to EQ animation codes with idle fallback. Legacy sessions without a draft keep the old spawn-at-focus behavior for the self-test.
- **Character and items (`Scripts/Game/Characters`, `Scripts/Game/Items`):** 12 classic races, 14 classes, 17 deities, valid classic race/class/deity combos, 68 start locations + guild hall ring offsets, classic XP curve to level 50, modifiers with source tooltips, effects, skills, equipment slots, about 2,700 items, 42 full 16-slot class gear sets (Starter/Medium/Best-in-Slot), and visual metadata for armor texture/tint and weapon model style.
- **Combat (`Scripts/Game/Combat`):** 210 abilities, 52 skills, 11 pet templates, spell scrolls for every class, bard songs/instruments/melody twisting, buffs/debuffs/CC, fizzles, skill-ups, auto-attack, coins, XP and smart Tab/click targeting.
- **World content (`Scripts/Game/Content`):** 21 researched classic zones with 257 NPCs/62 mobs, 80 guild halls, 369 dialog nodes, 77 quests, 31 roam paths; `ContentRuntime` handles spawning, roaming, respawn, dialogs, quest log, and vendors; `ContentWorldRenderer` spawns zone actors with name labels and target ring; `GameplaySession` wires input, targeting, combat, rewards, death/revive and zone travel.
- **UI (`Scripts/UI`):** rewritten live HUD, main menu/character creation with 3D doll, character sheet with equipment doll, Escape menu with GameSettings (graphics tab + gameplay/debug tab), UI edit mode, dialog window that fits its content, with the responses under the text, quest journal, 12-slot action bar with cast bar, and spell vendor window.
- **Zone:** each cell/tier is a static `MeshInstance3D` with visibility ranges 0–130 m, 130–360 m, 360–1800 m; sun with 2 shadow splits; `ConcavePolygonShape3D` collision.
- **Mobs:** `MobSimulation` is a deterministic 30 Hz orbit simulation (seeded, golden-angle spiral in a 42 m field around focus, 500 mobs). The nearest `--near` (default 16) mobs within `--near-distance` (default 85 m) are individual skinned scenes with their own `Skeleton3D` + `AnimationPlayer` (engine skinning, idle clip looped). Near mobs are normalized to the same height in meters as the far LOD using the rest-pose bounds of the scene Godot actually imported. Every remaining mob is drawn by one `MultiMesh` using the far LOD mesh and `Shaders/mob_far.gdshader`, which animates bob, sway and lean from `INSTANCE_CUSTOM` phase + `TIME`. Near slots stay preallocated in the MultiMesh and are parked below the world, so no instance buffer is reallocated during play.
- **HUD/map:** code-built Godot Controls (`UiKit`, `Hud`, `ZoneMapView`); no theme or font assets required.
- **Camera:** `CameraRig` — interactive third-person follow (right-drag orbit, wheel zoom, physics ray keeps terrain/walls from blocking the view), the old free-pan fallback when no player is attached, or the fixed benchmark orbit.

```
CampCheckGodot.csproj    project.godot    play.cmd    run.cmd    run.ps1    Scenes/{Main,Benchmark}.tscn    Shaders/mob_far.gdshader
Scripts/App/             entry scenes, options, window setup, main menu → world flow, zone travel
Scripts/Player/          PlayerController (avatar, movement, animations, step-up, fall rescue),
                         PlayerEquipmentVisuals (armor tint + procedural weapon mesh)
Scripts/World/           WorldSession, ZoneCacheReader, ZoneRenderer, CameraRig, EnvironmentBuilder,
                         MobNearTemplate, MobManager, TextureFactory, ContentWorldRenderer, Animations/
Scripts/Game/            GameplaySession + Characters/, Items/, Combat/, Content/
Scripts/UI/              Hud, MainMenuScreen, CharacterSheetUI, EscapeMenuUI, UiEditController,
                         DialogOverlay, QuestJournalUI, ActionBarUI, SpellVendorUI, ZoneMapView, …
Scripts/Benchmark/       BenchmarkRunner + BenchmarkResult
Scripts/Diagnostics/     SelfTestRunner
Shared/                  cache models, binary IO, asset index, map data, mob simulation
docs/reference/          researched classic data tables and rules
docs/research/           scale, character creation, combat/leveling, items research notes
tools/CampCheck.Converter/  CLI converter (glTF/PNG/OBJ readers, zone/mob/texture bakers, race heights)
tools/dev/               make_test_fixture.py (synthetic smoke-test data)
```

## Verification status and known limits

Phase 0 gate (your Windows PC, `benchmark.json`): **passed** — 3440×1440, RTX 3070 Laptop, 500 mobs, `avgFps 311.58`, `low1Fps 90.03`, `loadSeconds 1.963 s`.

Verified in the Linux cloud workspace (no GPU, no display, synthetic fixture only):

- `CampCheckGodot.csproj` Debug build: 0 warnings, 0 errors
- headless `--self-test` at 500 mobs: **90/90 checks pass** (`SELF_TEST_OK checks=90`), including 52 legacy checks, stitched terrain LOD cell borders (2,244 shared edges, 0 mismatches), open-edge LOD outline retention (22,069 tier points, 0 missing), oversized-cell visibility rules (fixture oversized cells: 0), canonical zone scale 3.048, facing dot 1.000 while running, character rules/XP self-check, combat/bard/pet/skill/scroll self-check, world content self-check (21 zones, 257 NPCs, 62 mobs, 80 guild halls, 369 dialogs, 77 quests, 31 roam paths, 66 zone lines), 323 items + 42/42 full gear sets, 5-unit UI snap, main menu draft, and an integrated Human Cleric gameplay session (guild-hall spawn, Tab target + ring, H dialog with options left, quest accept → kills → turn-in +120 XP/+25c, journal, character sheet 19 attributes/16 slots/tooltips, Escape graphics tab + 8 debug buttons → level 50 + Medium/BiS sets, action bar, vendor scroll purchase, 12 editable panels registered)
- headless benchmark scene run: completes and writes JSON (dummy renderer; **not** a valid FPS or load-time measurement; the 64×64 headless window intentionally fails the resolution gate); log shows `player=off gameplay=off`
- headless interactive start (`--skip-menu`): logs `CAMP_CHECK_PLAYER_READY`, `CAMP_CHECK_GAMEPLAY_READY`, `CAMP_CHECK_LOAD_OK ... player=on gameplay=on` with no script errors; title-screen boot stays open with no errors
- `run.ps1` / `run.cmd` are Windows-only; not executed in the cloud

**Not yet verified (needs your Windows PC with local EQ assets and GPU):**

- real GPU visuals and feel: inspect character scale vs. the zone, armor tint/texture swaps, weapon shapes, camera, animations, UI layout, dialog gradient and editor drag/resize on screen
- real EQ clips: the fixture `hum.gltf` only has `Idle`, so walk/run/swim/cast/instrument/attack/damage/death animations are mapped and state-tested but their real clips depend on your local model files containing the matching EQ animation codes
- only `gfaydark` is expected in your local cache. Other race start zones need converter caches; until then the game uses the converted zone and shows a HUD notice with the correct guild hall offset fallback. Zone lines, boats and travel spells prepare the target zone on the first visit; see [zone lines](docs/reference/zone-lines.md)
- content positions (spawns, guild halls, roam paths) are researched name/dialog/quest/line data placed at offsets relative to the zone focus, not exact EQ world coordinates (there is no extracted EQ loc→world matrix yet)
- zone content is a curated classic set (21 zones, 62 mobs, 80 guild halls), not every mob in every zone; weapon appearance uses procedural styled meshes if local assets have no per-item weapon models; item armor swaps use tint + texture key on the character materials
- selftest prints Godot dummy-renderer shutdown warnings (leaked static resources/fonts) after `SELF_TEST_OK`; exit code is 0
- legacy `run.ps1` may still bake only the single `-Zone` you pass; bake additional start zones explicitly if you want their exact zones
- research sources and assumptions are recorded in `docs/research/character-creation.md`, `combat-and-leveling.md`, `world-scale-items.md` and `docs/reference/`
