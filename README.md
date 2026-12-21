# Camp Check — Godot Port (Phase 1: Player in Zone)

Godot **4.8 .NET (C#)** port of Camp Check. The Phase 0 performance gate passed on the real PC (`avgFps 311.58`, `low1Fps 90.03`, `loadSeconds 1.963` at 3440×1440 on an RTX 3070 Laptop with 500 mobs), so the project is now in Phase 1.

This slice adds the first playable piece on top of the Phase 0 world:

- a third-person human avatar at the zone focus (same normalized model as near mobs)
- **WASD** movement relative to the camera, **Space** jump, **Shift** walk, right-drag orbit, wheel zoom
- capsule `CharacterBody3D` on the baked zone triangle collision, with step-up (lips up to 1.0 m) and fall rescue
- follow camera that pulls in when terrain or walls block the view
- minimap/world-map blue arrow showing the player's position and facing

The Phase 0 benchmark scene is unchanged and still runs with `.\run.cmd` (camera-only, no player).

No EverQuest assets are in this repository. Assets and caches stay local and disposable.

---

## Requirements

| Item | Needed |
| --- | --- |
| OS for the real gate | Windows 10/11 x64 with a Vulkan-capable GPU (Forward+) |
| Engine | **Godot 4.8 .NET** (`Godot_v4.8-stable_mono_win64.zip`) |
| SDK | **.NET 10 SDK** (Godot 4.8 targets `net10.0`) |
| Git | **Git for Windows** on `PATH` (used by `.\play.cmd` to get the latest code) |
| Local EQ assets | Output of the Camp Check extractor in `%APPDATA%\CampCheck\eq-assets` (override with `CAMPCHECK_EQ_ASSETS` or `-Assets`) |
| Cache | `%APPDATA%\CampCheck\godot-cache` (override with `CAMPCHECK_GODOT_CACHE` or `-Cache`), safe to delete any time |

---

## Quick start: one script

In PowerShell at the repository root, get the latest code from GitHub and start the game:

```powershell
.\play.cmd
```

`play.cmd` checks that the repository is on `main`, runs `git pull --ff-only origin main`, then starts `run.cmd game`. If the update or the game fails, it shows the reason and waits for a key press. Extra options go to `run.ps1`, for example `.\play.cmd -Mobs 200`.

To run the benchmark gate instead:

```powershell
.\run.cmd
```

No arguments needed. `run.cmd` checks .NET 10, finds your Godot 4.8 .NET `.exe` (Downloads, `C:\Tools`, `PATH`, or a saved path), builds both projects, bakes **Greater Faydark** (`gfaydark`) with mob `hum` when the cache is missing or stale, runs the benchmark, and prints a PASS/FAIL summary.

| Command | What it does |
| --- | --- |
| `.\play.cmd` | Get the latest `main` from GitHub, then play the game |
| `.\run.cmd` | Benchmark (the gate): 3440×1440, 500 mobs, vsync off, shadows on, 20 s sample, then summary |
| `.\run.cmd game` | Play the Phase 1 slice (WASD move, Space jump, Shift walk, right-drag orbit, wheel zoom, M world map) |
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
- Default unit scale is `1.8 m / human bind-pose height`; override with `--scale <m/unit>`.
- The converter rewrites `<cache>/<zone>/` from scratch, writes `zone.json`, `cells/cell_x_z.bin`, `collision.bin`, `map.bin`, `mob_far.bin`, `textures/<hash>.rgba`, and records the zone in `<cache>/last_zone.txt`.
- Converter options: `--assets`, `--cache`, `--zone`, `--mob`, `--cell-size` (64), `--scale`, `--max-texture` (1024), `--list`, `--verbose`, `--help`.

### Play the interactive slice

```powershell
& $godot --path . res://Scenes/Main.tscn
# or simply: & $godot --path .
```

Controls: **WASD** move (relative to the camera), **Space** jump, **Shift** walk (slower), **right-drag** orbit the camera, **mouse wheel** zoom, **M** toggle the full-screen world map (**Esc** closes it).

HUD: player health/mana/endurance frame (top-left), live FPS / mobs (near/far) / draw calls / primitives strip (top-center), zone minimap with live mob dots and a blue player arrow (top-right), zone + cache + load-time info (bottom-left), an empty target frame (bottom-right; targeting is the next slice), and the world map overlay. In benchmark mode the minimap arrow stays on the benchmark camera.

Other runtime options go after `--`, e.g. `& $godot --path . -- --mobs 400 --near 12 --zone gfaydark --help`.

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
& $godot --headless --path . -- --self-test --mobs 500
```

It loads the last baked zone (or pass `--zone`, `--cache`, `--assets`) and checks: cache format and metadata, cell count, LOD nodes and triangle totals, collision face count, map grid + uploaded map texture, texture decode count (0 fallbacks), mob count, far `MultiMesh` preallocation, near/far split, near `AnimationPlayer` playback, a deterministic 180-tick simulation comparison, live simulation ticking, HUD minimap/world-map toggle, the player controller (spawn settles on collision, WASD run, jump/land, 0.30 m step-up, fall rescue, Shift walk, camera follow and map marker), and a few pumped frames through `session.Process`.

It prints `SELF_TEST_OK checks=N` and exits `0`, or `SELF_TEST_FAILED` and exits `1`. It does **not** measure real FPS or load time.

### Synthetic fixture smoke test (optional, works without EQ assets)

Synthetic geometry only, no EverQuest data. Useful for CI or before your extractor is ready.

```powershell
python tools/dev/make_test_fixture.py "$env:TEMP\campcheck-fixture\assets"
dotnet run --project tools/CampCheck.Converter -c Release -- --assets "$env:TEMP\campcheck-fixture\assets" --cache "$env:TEMP\campcheck-fixture\cache" --zone testzone --mob hum
& $godot --headless --path . -- --self-test --zone testzone --cache "$env:TEMP\campcheck-fixture\cache" --assets "$env:TEMP\campcheck-fixture\assets" --mobs 500
```

---

## What the slice contains

**Converter + shared core (`tools/CampCheck.Converter`, `Shared/`)** — standalone .NET 10 console app; pure C# shared with the game.

- zone glTF split into 64 m XZ cells with three LOD tiers (vertex-clustering LOD; a cell keeps fewer tiers if reduction is not possible)
- collision from the extractor's `_col.obj` (falls back to zone tier 0 triangles if missing)
- baked top-down shaded map + float height grid, zone focus selected from the largest flat walkable area
- one mob glTF baked into a far LOD (target ≈288 triangles, few material surfaces) plus raw RGBA textures and metadata
- baked cell/Far-mob indices keep **glTF winding** (counter-clockwise front faces); the runtime reverses each triangle when it builds the Godot `ArrayMesh`, because Godot expects clockwise front faces for single-sided surfaces. Collision and the map are unaffected.

**Runtime (`Scripts/`, `Scenes/`, `Shaders/`)** — Godot 4.8 .NET / C#.

- **Load:** cache reads, texture decode and mesh building run on worker threads while the loading screen is visible; the near mob glTF is imported once with `GltfDocument` and its `PackedScene` is cached under `user://mob_near_cache` (delete that folder to force a re-import).
- **Player (`Scripts/Player/PlayerController.cs`):** interactive sessions spawn a third-person human avatar at the zone focus using the same normalized near-mob template (1.8 m tall; clip priority follows the mod's EQ codes `p01` idle, `l01` walk, `l02` run, falling back to idle if the glTF has no movement clip). A capsule `CharacterBody3D` moves on the baked triangle collision at 5.6 m/s (2.2 m/s walking), jumps 1.2 m, steps up lips up to 1.0 m, falls with gravity, rescues to the last safe ground when it drops 25 m or leaves the zone bounds, and faces its movement direction. Movement is camera-relative; tests inject deterministic input.
- **Zone:** each cell/tier is a static `MeshInstance3D` with visibility ranges 0–130 m, 130–360 m, 360–1800 m; sun with 2 shadow splits; `ConcavePolygonShape3D` collision.
- **Mobs:** `MobSimulation` is a deterministic 30 Hz orbit simulation (seeded, golden-angle spiral in a 42 m field around focus, 500 mobs). The nearest `--near` (default 16) mobs within `--near-distance` (default 85 m) are individual skinned scenes with their own `Skeleton3D` + `AnimationPlayer` (engine skinning, idle clip looped). Near mobs are normalized to the same height in meters as the far LOD using the rest-pose bounds of the scene Godot actually imported. Every remaining mob is drawn by one `MultiMesh` using the far LOD mesh and `Shaders/mob_far.gdshader`, which animates bob, sway and lean from `INSTANCE_CUSTOM` phase + `TIME`. Near slots stay preallocated in the MultiMesh and are parked below the world, so no instance buffer is reallocated during play.
- **HUD/map:** code-built Godot Controls (`UiKit`, `Hud`, `MinimapCanvas`); no theme or font assets required.
- **Camera:** `CameraRig` — interactive third-person follow (right-drag orbit, wheel zoom, physics ray keeps terrain/walls from blocking the view), the old free-pan fallback when no player is attached, or the fixed benchmark orbit.

```
CampCheckGodot.csproj    project.godot    play.cmd    run.cmd    run.ps1    Scenes/{Main,Benchmark}.tscn    Shaders/mob_far.gdshader
Scripts/App/             entry scenes, options, window setup
Scripts/Player/          PlayerController (avatar, movement, step-up, fall rescue)
Scripts/World/           WorldSession, ZoneCacheReader, ZoneRenderer, CameraRig, EnvironmentBuilder,
                         MobNearTemplate, MobManager, TextureFactory
Scripts/UI/              Hud, MinimapCanvas, LoadingScreen, UiKit
Scripts/Benchmark/       BenchmarkRunner + BenchmarkResult
Scripts/Diagnostics/     SelfTestRunner
Shared/                  cache models, binary IO, asset index, map data, mob simulation
tools/CampCheck.Converter/  CLI converter (glTF/PNG/OBJ readers, zone/mob/texture bakers)
tools/dev/               make_test_fixture.py (synthetic smoke-test data)
```

## Verification status and known limits

Phase 0 gate (your Windows PC, `benchmark.json`): **passed** — 3440×1440, RTX 3070 Laptop, 500 mobs, `avgFps 311.58`, `low1Fps 90.03`, `loadSeconds 1.963 s`.

Verified in the Linux cloud workspace (no GPU, no display, synthetic fixture only):

- converter Release build (0 warnings) and fixture bake: 15,032 zone triangles, 16 cells, 3 LOD tiers, 12,800 collision triangles, 1024×1024 map, 1,944-triangle skinned mob with `Idle` and a 288-triangle far LOD, 3 textures, 0 fallbacks
- `CampCheckGodot.csproj` Debug build: 0 warnings, 0 errors; Godot headless import succeeds
- headless `--self-test` at 500 mobs: **52/52 checks pass** (`SELF_TEST_OK checks=52`), including the player: settles on zone collision at the map focus, runs 2.7 m in 0.5 s, jumps 1.14 m and lands, steps up a 0.30 m lip (+0.32 m, 2.2 m forward), fall rescue returns to the last safe ground, Shift walks at 2.2 m/s, camera follows, minimap/world-map show the player marker
- headless benchmark scene run: completes and writes JSON (dummy renderer; **not** a valid FPS or load-time measurement; the 64×64 headless window intentionally fails the resolution gate) and does not create a player
- headless interactive start: logs `CAMP_CHECK_PLAYER_READY` and `CAMP_CHECK_LOAD_OK ... player=on` with no errors
- `run.ps1` / `run.cmd` are Windows-only; the edited `run.ps1` syntax was checked with PowerShell 7 separately

**Not yet verified:**

- real GPU visuals and feel of the player slice on your Windows PC — run `.\run.cmd game`; check the avatar height, walk/run animation switching on the real `hum` glTF, camera follow/collision, step-up on real Kelethin lips, and the player arrow on the minimap
- the Phase 0 winding/height/camera fixes are confirmed by your benchmark numbers only (no screenshot)
- player walk/run clips depend on the human glTF containing EQ movement clips (`l01`/`l02` etc.); the synthetic fixture only has `Idle`, so only idle playback was tested here
- spawn is the zone focus (largest flat walkable area), not the exact Kelethin start from `start_zones.json`; zone lines, targeting, auto-attack, combat, stats/gear and save files are not in this slice yet
- `gfaydark` `zoneHeightMeters` is 899 m in the last benchmark, which looks like a few outlier vertices in the bounds; the player uses the map/ground and fall rescue, not the raw AABB, but it is worth checking later
