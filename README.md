# Camp Check — Godot Phase 0 Slice

Godot **4.8 .NET (C#)** implementation of the Phase 0 gate from `docs/godot-migration-proposal.md`:

- one baked EverQuest zone, streamed as cells with three LOD tiers
- 300–500 animated mobs around the zone focus (default **500**)
- basic HUD (player/target bars, live perf strip) and zone map + full-screen world map
- target resolution **3440×1440**
- go/no-go gate: **average FPS ≥ 60** and **load ≤ 5 s** on the real PC

No EverQuest assets are in this repository. Assets and caches stay local and disposable.

---

## Requirements

| Item | Needed |
| --- | --- |
| OS for the real gate | Windows 10/11 x64 with a Vulkan-capable GPU (Forward+) |
| Engine | **Godot 4.8 .NET** (mono build, e.g. `Godot_v4.8-stable_mono_win64.exe`) |
| SDK | **.NET 10 SDK** (Godot 4.8 targets `net10.0`) |
| Local EQ assets | Output of the Camp Check extractor in `%APPDATA%\CampCheck\eq-assets` (override with `CAMPCHECK_EQ_ASSETS` or `--assets`) |
| Cache | `%APPDATA%\CampCheck\godot-cache` (override with `CAMPCHECK_GODOT_CACHE` or `--cache`), safe to delete any time |
| Optional | Python 3 only for the synthetic fixture smoke test |

The extractor folder is expected to contain `manifest.json` (races; zones/mobs either there or in `world/world-manifest.json`), the zone `.gltf` + `_col.obj` collision + PNG textures, and mob/race `.gltf` models.

In PowerShell below, set your engine path once:

```powershell
$godot = "C:\Tools\Godot_v4.8-stable_mono_win64.exe"   # <-- replace with your path
```

---

## 1. Build

```powershell
dotnet build CampCheckGodot.csproj -c Debug
```

The converter is built automatically by `dotnet run` below. If Godot asks for imports on first open, run `& $godot --headless --path . --import` once.

## 2. Bake one zone (local, offline)

```powershell
# See what the extractor wrote to your local asset folder
dotnet run --project tools/CampCheck.Converter -c Release -- --list

# Bake a specific zone with the default mob (race "hum")
dotnet run --project tools/CampCheck.Converter -c Release -- --zone eastcommons --mob hum
```

- If you omit `--zone` and several zones exist, the converter lists them and prompts.
- `--zone auto` picks the first sorted zone without prompting.
- Default mob is race `hum`; override with `--mob <code>` (or `--mob auto` for first available).
- Default unit scale is `1.8 m / human bind-pose height`; override with `--scale <m/unit>`.
- The converter rewrites `<cache>/<zone>/` from scratch, writes `zone.json`, `cells/cell_x_z.bin`, `collision.bin`, `map.bin`, `mob_far.bin`, `textures/<hash>.rgba`, and records the zone in `<cache>/last_zone.txt`.
- Converter options: `--assets`, `--cache`, `--zone`, `--mob`, `--cell-size` (64), `--scale`, `--max-texture` (1024), `--list`, `--verbose`, `--help`.

## 3. Run the interactive slice

```powershell
& $godot --path . res://Scenes/Main.tscn
# or simply: & $godot --path .
```

Controls: **WASD** pan, **right-drag** orbit, **mouse wheel** zoom, **Shift** pan boost, **M** toggle the full-screen world map (**Esc** closes it).

HUD: player health/mana/endurance frame (top-left), live FPS / mobs (near/far) / draw calls / primitives strip (top-center), zone minimap with live mob dots and camera arrow (top-right), zone + cache + load-time info (bottom-left), target health frame (bottom-right), and the world map overlay.

Other runtime options go after `--`, e.g. `& $godot --path . -- --mobs 400 --near 12 --zone eastcommons --help`.

## 4. Run the benchmark (the real gate)

```powershell
& $godot --path . res://Scenes/Benchmark.tscn -- --mobs 500 --vsync off --shadows on
```

The benchmark scene always runs the heavy scene. Defaults:

- 3440×1440 **borderless windowed** (`--fullscreen` uses fullscreen instead), Forward+, MSAA/FXAA/TAA off
- **vsync off**, shadows on, anisotropic 4×, 2048 directional shadow with 2 splits
- **500 mobs**: up to 16 nearest skinned mob animations within 85 m, the rest in one far `MultiMesh`
- deterministic fixed orbit camera (32 s period, 38 m away, 0.36 rad elevation), no input read during the run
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
- The report also records the actual window size, GPU/vendor/API, renderer, OS, Godot version, zone/mob/cell/triangle counts and average draw calls/primitives.

Useful overrides: `--duration <s>`, `--warmup <s>`, `--near <0..64>`, `--near-distance <m>`, `--mobs <1..500>`, `--zone`, `--cache`, `--assets`, `--fullscreen`, `--no-quit`, `--report <file>`. `-- --help` lists everything. `Main.tscn` also accepts `--benchmark`.

Use the defaults above for an official result; keep the 20 s sample. VSync-on runs are capped by the display and are not gate runs.

## 5. Headless self-test (no GPU needed)

```powershell
& $godot --headless --path . -- --self-test --mobs 500
```

It loads the last baked zone (or pass `--zone`, `--cache`, `--assets`) and checks: cache format and metadata, cell count, LOD nodes and triangle totals, collision face count, map grid + uploaded map texture, texture decode count (0 fallbacks), mob count, far `MultiMesh` preallocation, near/far split, near `AnimationPlayer` playback, a deterministic 180-tick simulation comparison, live simulation ticking, HUD minimap/world-map toggle, and a few pumped frames through `session.Process`.

It prints `SELF_TEST_OK checks=N` and exits `0`, or `SELF_TEST_FAILED` and exits `1`. It does **not** measure real FPS or load time.

## 6. Synthetic fixture smoke test (optional, works without EQ assets)

Synthetic geometry only, no EverQuest data. Useful for CI or before your extractor is ready.

```powershell
python tools/dev/make_test_fixture.py "$env:TEMP\campcheck-fixture\assets"
dotnet run --project tools/CampCheck.Converter -c Release -- --assets "$env:TEMP\campcheck-fixture\assets" --cache "$env:TEMP\campcheck-fixture\cache" --zone testzone --mob hum
& $godot --headless --path . -- --self-test --zone testzone --cache "$env:TEMP\campcheck-fixture\cache" --assets "$env:TEMP\campcheck-fixture\assets" --mobs 500
```

For a visual fixture run (not a performance result):

```powershell
& $godot --path . res://Scenes/Benchmark.tscn -- --zone testzone --cache "$env:TEMP\campcheck-fixture\cache" --assets "$env:TEMP\campcheck-fixture\assets" --mobs 500
```

---

## What the slice contains

**Converter + shared core (`tools/CampCheck.Converter`, `Shared/`)** — standalone .NET 10 console app; pure C# shared with the game.

- zone glTF split into 64 m XZ cells with three LOD tiers (vertex-clustering LOD; a cell keeps fewer tiers if reduction is not possible)
- collision from the extractor's `_col.obj` (falls back to zone tier 0 triangles if missing)
- baked top-down shaded map + float height grid, zone focus selected from the largest flat walkable area
- one mob glTF baked into a far LOD (target ≈288 triangles, few material surfaces) plus raw RGBA textures and metadata
- binary cache readers/writers and DTOs shared by converter and runtime (`CacheFormat.Version = 1`)

**Runtime (`Scripts/`, `Scenes/`, `Shaders/`)** — Godot 4.8 .NET / C#.

- **Load:** cache reads, texture decode and mesh building run on worker threads while the loading screen is visible; the near mob glTF is imported once with `GltfDocument` and its `PackedScene` is cached under `user://mob_near_cache` (delete that folder to force a re-import).
- **Zone:** each cell/tier is a static `MeshInstance3D` with visibility ranges 0–130 m, 130–360 m, 360–1800 m; sun with 2 shadow splits; `ConcavePolygonShape3D` collision.
- **Mobs:** `MobSimulation` is a deterministic 30 Hz orbit simulation (seeded, golden-angle spiral in a 42 m field around focus, 500 mobs). The nearest `--near` (default 16) mobs within `--near-distance` (default 85 m) are individual skinned scenes with their own `Skeleton3D` + `AnimationPlayer` (engine skinning, idle clip looped). Every remaining mob is drawn by one `MultiMesh` using the far LOD mesh and `Shaders/mob_far.gdshader`, which animates bob, sway and lean from `INSTANCE_CUSTOM` phase + `TIME`. Near slots stay preallocated in the MultiMesh and are parked below the world, so no instance buffer is reallocated during play.
- **HUD/map:** code-built Godot Controls (`UiKit`, `Hud`, `MinimapCanvas`); no theme or font assets required.
- **Camera:** `CameraRig` — interactive orbit/pan or the fixed benchmark orbit.

```
CampCheckGodot.csproj    project.godot    Scenes/{Main,Benchmark}.tscn    Shaders/mob_far.gdshader
Scripts/App/             entry scenes, options, window setup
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

Verified in the Linux cloud workspace (no GPU, no display, synthetic fixture only):

- converter Release build (0 warnings) and fixture bake: 15,032 zone triangles, 16 cells, 3 LOD tiers (17,034 / 5,827 / 1,497 triangles), 12,800 collision triangles, 1024×1024 map, 1,944-triangle skinned mob with `Idle` and a 288-triangle far LOD, 3 textures decoded, 0 fallbacks
- `CampCheckGodot.csproj` Debug build: 0 warnings, 0 errors
- Godot 4.8 .NET headless import and headless interactive start: no errors
- headless `--self-test` at 300 and 500 mobs: all checks pass (`SELF_TEST_OK checks=33`), 16 skinned near actors playing `Idle`, far `MultiMesh` with 500 preallocated instances, deterministic simulation
- headless benchmark scene run: completes, writes JSON, prints `BENCHMARK_RESULT` (dummy renderer; **not** a valid FPS or load-time measurement; the 64×64 headless window intentionally fails the resolution gate)

**Not yet verified:**

- real GPU FPS at 3440×1440, frame pacing / 1% low, and load time on your Windows PC — run `Scenes/Benchmark.tscn` locally; that result is the gate
- conversion and runtime behavior on real EverQuest assets (the real `eq-assets` folder is not available in the cloud); the near-mob glTF must import through Godot's `GltfDocument` and contain at least one animation clip for skinned near mobs to play
- visual layout on the real 3440×1440 display (HUD panels were compiled and headless-smoke-tested, not viewed)
