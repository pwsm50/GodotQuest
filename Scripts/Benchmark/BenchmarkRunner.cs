using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using CampCheck.Shared;
using Godot;

namespace CampCheck;

public sealed class BenchmarkResult
{
    public int SchemaVersion { get; set; } = 1;
    public string TimestampUtc { get; set; } = "";
    public string Zone { get; set; } = "";
    public string ZoneName { get; set; } = "";
    public string MobName { get; set; } = "";
    public int MobCount { get; set; }
    public int NearLimit { get; set; }
    public double AvgNearMobs { get; set; }
    public double AvgFarMobs { get; set; }
    public float NearDistanceMeters { get; set; }
    public double NearMobTriangles { get; set; }
    public int FarMobTriangles { get; set; }
    public int ZoneCells { get; set; }
    public int ZoneTier0Triangles { get; set; }
    public int ZoneTier1Triangles { get; set; }
    public int ZoneTier2Triangles { get; set; }
    public double LoadSeconds { get; set; }
    public double LoadWorkSeconds { get; set; }
    public double CacheReadMs { get; set; }
    public double MeshBuildMs { get; set; }
    public double NearMobLoadMs { get; set; }
    public bool NearMobFromSceneCache { get; set; }
    public double WarmupSeconds { get; set; }
    public double SampleSeconds { get; set; }
    public int Frames { get; set; }
    public double AvgFps { get; set; }
    public double Low1Fps { get; set; }
    public double AvgFrameMs { get; set; }
    public double P99FrameMs { get; set; }
    public double MaxFrameMs { get; set; }
    public double AvgDrawCalls { get; set; }
    public double AvgPrimitives { get; set; }
    public int NearAnimationPlayers { get; set; }
    public int NearSpawnTotal { get; set; }
    public float UnitScale { get; set; }
    public float ZoneSizeXMeters { get; set; }
    public float ZoneSizeZMeters { get; set; }
    public float ZoneHeightMeters { get; set; }
    public int ZoneMaterials { get; set; }
    public int Textures { get; set; }
    public int TextureFallbacks { get; set; }
    public float MobHeightMeters { get; set; }
    public float NearMobTemplateRestHeight { get; set; }
    public float NearMobScale { get; set; }
    public float NearMobVisualHeightMeters { get; set; }
    public bool Passed { get; set; }
    public bool ResolutionMatched { get; set; }
    public double GateMinAvgFps { get; set; } = 60.0;
    public double GateMaxLoadSeconds { get; set; } = 5.0;
    public string ResolutionRequested { get; set; } = "3440x1440";
    public int WindowWidth { get; set; }
    public int WindowHeight { get; set; }
    public bool WindowVsync { get; set; }
    public bool Shadows { get; set; }
    public string SettingsSummary { get; set; } = "";
    public string Renderer { get; set; } = "";
    public string GpuName { get; set; } = "";
    public string GpuVendor { get; set; } = "";
    public string GpuApi { get; set; } = "";
    public string Os { get; set; } = "";
    public int ProcessorCount { get; set; }
    public string GodotVersion { get; set; } = "";
    public string ReportPath { get; set; } = "";
    public List<string> Notes { get; set; } = new();
}

/// <summary>
/// Deterministic benchmark: warm up, sample every rendered frame for --duration seconds, compute average
/// FPS, 1% low, draw calls and primitives, apply the Phase 0 gate, write benchmark.json and print it.
/// </summary>
public partial class BenchmarkRunner : Node
{
    private static readonly JsonSerializerOptions PrettyJson = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };
    private static readonly JsonSerializerOptions CompactJson = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
    };

    private enum Phase { Warmup, Sampling, Finished }

    private readonly WorldSession _session;
    private readonly CmdLineOptions _opts;
    private readonly List<float> _frameMs = new(8192);
    private readonly double _startedAt;
    private Phase _phase;
    private double _phaseStartedAt;
    private double _finishedAt;
    private double _sampleStart;
    private double _sumDraws;
    private double _sumPrims;
    private double _sumNear;
    private double _sumFar;
    private double _maxFrameMs;
    private bool _wroteReport;
    private BenchmarkResult? _result;

    public BenchmarkRunner(WorldSession session, CmdLineOptions opts)
    {
        Name = "BenchmarkRunner";
        _session = session;
        _opts = opts;
        _startedAt = Now();
        _phase = opts.Warmup > 0.01f ? Phase.Warmup : Phase.Sampling;
        _phaseStartedAt = _startedAt;
        _sampleStart = _startedAt;
    }

    public bool IsFinished => _phase == Phase.Finished;
    public BenchmarkResult? Result => _result;

    private static double Now() => Time.GetTicksUsec() / 1_000_000.0;

    /// <summary>Called once by CampCheckApp right after this node is added to the tree.</summary>
    public void Begin()
    {
        GD.Print($"Camp Check benchmark: mobs={_session.Mobs.TotalMobs}, near={_session.Mobs.NearCount}, far={_session.Mobs.FarCount}, " +
                 $"warmup={_opts.Warmup:0.0}s, sample={_opts.Duration:0.0}s, vsync={(_opts.Vsync ? "on" : "off")}, shadows={(_opts.Shadows ? "on" : "off")}");
        UpdateHud(0);
    }

    public override void _Process(double delta)
    {
        double now = Now();
        int draws = (int)Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame);
        int prims = (int)Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame);

        switch (_phase)
        {
            case Phase.Warmup:
            {
                double elapsed = now - _phaseStartedAt;
                if (elapsed >= _opts.Warmup)
                {
                    EnterSampling(now);
                    return;
                }
                UpdateHud(elapsed / Math.Max(_opts.Warmup, 0.001) * 0.2);
                break;
            }
            case Phase.Sampling:
            {
                double elapsed = now - _sampleStart;
                // Skip the transition frame so every counted frame covers a full rendered interval.
                if (now > _sampleStart)
                {
                    double frameMs = delta * 1000.0;
                    if (frameMs <= 0 || double.IsNaN(frameMs)) frameMs = (now - _phaseStartedAt) * 1000.0;
                    _phaseStartedAt = now;
                    _frameMs.Add((float)frameMs);
                    _maxFrameMs = Math.Max(_maxFrameMs, frameMs);
                    _sumDraws += draws;
                    _sumPrims += prims;
                    _sumNear += _session.Mobs.NearCount;
                    _sumFar += _session.Mobs.FarCount;
                }

                if (elapsed >= _opts.Duration && _frameMs.Count > 0)
                {
                    Finish(now);
                    break;
                }
                UpdateHud(0.2 + 0.8 * Math.Clamp(elapsed / Math.Max(_opts.Duration, 0.01), 0.0, 1.0));
                break;
            }
            case Phase.Finished:
            {
                if (!_opts.NoQuit && now - _finishedAt >= _opts.QuitDelay)
                    GetTree().Quit(0);
                break;
            }
        }
    }

    private void EnterSampling(double now)
    {
        _phase = Phase.Sampling;
        _sampleStart = now;
        _phaseStartedAt = now;
        _frameMs.Clear();
        _sumDraws = _sumPrims = _sumNear = _sumFar = 0;
        _maxFrameMs = 0;
        GD.Print("Camp Check benchmark: warmup done, sampling started.");
    }

    private void UpdateHud(double progress01)
    {
        double elapsed = _phase == Phase.Sampling ? Math.Max(0, Now() - _sampleStart) : 0;
        double avg = elapsed > 0.05 ? _frameMs.Count / elapsed : 0;
        double low1 = ComputeLow1Fps(out _);
        string phaseText = _phase switch
        {
            Phase.Warmup => $"Warmup {Math.Min(Now() - _phaseStartedAt, _opts.Warmup):0.0} / {_opts.Warmup:0.0} s  (shaders, animation and caches warming)",
            Phase.Sampling => $"Sampling {elapsed:0.0} / {_opts.Duration:0.0} s  —  {_frameMs.Count} frames",
            _ => "Complete",
        };
        _session.Hud.UpdateBenchmark(phaseText, progress01, avg, low1,
            _session.Mobs.NearCount, _session.Mobs.FarCount,
            (int)Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame),
            (int)Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame));
    }

    private double ComputeLow1Fps(out double avgFrameMs)
    {
        avgFrameMs = 0;
        if (_frameMs.Count == 0) return 0;
        double sum = 0;
        foreach (float f in _frameMs) sum += f;
        avgFrameMs = sum / _frameMs.Count;
        return avgFrameMs > 0 ? 1000.0 / avgFrameMs : 0;
    }

    private void Finish(double now)
    {
        _phase = Phase.Finished;
        _finishedAt = now;
        double sampleSeconds = Math.Max(now - _sampleStart, 1e-6);
        int frames = _frameMs.Count;

        var sorted = new List<float>(_frameMs);
        sorted.Sort();
        double sumMs = 0;
        foreach (float f in sorted) sumMs += f;
        double avgFrameMs = sumMs / frames;
        double avgFps = frames / sampleSeconds;
        int slowCount = Math.Max(1, (int)Math.Ceiling(frames * 0.01));
        double slowSum = 0;
        for (int i = sorted.Count - slowCount; i < sorted.Count; i++) slowSum += sorted[i];
        double slowAvgMs = slowSum / slowCount;
        double low1Fps = slowAvgMs > 0 ? 1000.0 / slowAvgMs : 0;
        int p99Index = Math.Clamp((int)Math.Floor((sorted.Count - 1) * 0.99), 0, sorted.Count - 1);
        double p99Ms = sorted[p99Index];

        Vector2I windowSize = GetWindow().Size;
        string gpuName = SafeProbe(static () => RenderingServer.GetVideoAdapterName(), "unknown");
        string gpuVendor = SafeProbe(static () => RenderingServer.GetVideoAdapterVendor(), "unknown");
        string gpuApi = SafeProbe(static () => RenderingServer.GetVideoAdapterApiVersion(), "unknown");
        string renderer = SafeProbe(static () => RenderingServer.GetCurrentRenderingMethod(), "unknown");
        string osName = SafeProbe(static () => OS.GetName(), "unknown");
        var version = Engine.GetVersionInfo();
        string godotVersion = version.TryGetValue("string", out Variant v) ? v.AsString() : "4.8";

        bool resolutionMatched = windowSize.X >= WindowSetup.TargetWidth && windowSize.Y >= WindowSetup.TargetHeight;
        var meta = _session.Meta;
        int tier1Tris = 0, tier2Tris = 0;
        foreach (CellMeta cell in meta.Cells)
        {
            foreach (LodMeta lod in cell.Lods)
            {
                if (lod.Tier == 1) tier1Tris += lod.Triangles;
                else if (lod.Tier == 2) tier2Tris += lod.Triangles;
            }
        }

        string reportPath = string.IsNullOrWhiteSpace(_opts.ReportPath)
            ? Path.Combine(_session.CacheRoot, CacheFormat.BenchmarkFileName)
            : Path.GetFullPath(_opts.ReportPath);

        var result = new BenchmarkResult
        {
            TimestampUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
            Zone = _session.ZoneCode,
            ZoneName = meta.ZoneName,
            MobName = meta.Mob.Name,
            MobCount = _session.Mobs.TotalMobs,
            NearLimit = _opts.NearLimit,
            AvgNearMobs = _sumNear / frames,
            AvgFarMobs = _sumFar / frames,
            NearDistanceMeters = _opts.NearDistance,
            NearMobTriangles = meta.Mob.FarSourceTriangles,
            FarMobTriangles = meta.Mob.FarTriangles,
            ZoneCells = meta.Cells.Count,
            ZoneTier0Triangles = meta.Stats.Tier0Triangles,
            ZoneTier1Triangles = tier1Tris,
            ZoneTier2Triangles = tier2Tris,
            LoadSeconds = _session.LoadSeconds,
            LoadWorkSeconds = _session.LoadWorkSeconds,
            CacheReadMs = _session.CacheReadMs,
            MeshBuildMs = _session.MeshBuildMs,
            NearMobLoadMs = _session.NearMobLoadMs,
            NearMobFromSceneCache = _session.NearMobFromSceneCache,
            WarmupSeconds = _opts.Warmup,
            SampleSeconds = sampleSeconds,
            Frames = frames,
            AvgFps = avgFps,
            Low1Fps = low1Fps,
            AvgFrameMs = avgFrameMs,
            P99FrameMs = p99Ms,
            MaxFrameMs = _maxFrameMs,
            AvgDrawCalls = _sumDraws / frames,
            AvgPrimitives = _sumPrims / frames,
            NearAnimationPlayers = _session.Mobs.NearAnimationCount,
            NearSpawnTotal = _session.Mobs.NearSpawnTotal,
            UnitScale = meta.UnitScale,
            ZoneSizeXMeters = meta.Bounds.MaxX - meta.Bounds.MinX,
            ZoneSizeZMeters = meta.Bounds.MaxZ - meta.Bounds.MinZ,
            ZoneHeightMeters = meta.Bounds.MaxY - meta.Bounds.MinY,
            ZoneMaterials = meta.Materials.Count,
            Textures = _session.TextureCount,
            TextureFallbacks = _session.TextureFallbackCount,
            MobHeightMeters = meta.Mob.HeightMeters,
            NearMobTemplateRestHeight = _session.Mobs.TemplateRestHeight,
            NearMobScale = _session.Mobs.NearScale,
            NearMobVisualHeightMeters = _session.Mobs.NearTargetHeightMeters,
            Passed = avgFps >= 60.0 && _session.LoadSeconds <= 5.0 && resolutionMatched,
            ResolutionMatched = resolutionMatched,
            ResolutionRequested = $"{WindowSetup.TargetWidth}x{WindowSetup.TargetHeight}",
            WindowWidth = windowSize.X,
            WindowHeight = windowSize.Y,
            WindowVsync = _opts.Vsync,
            Shadows = _opts.Shadows,
            SettingsSummary = $"{windowSize.X}×{windowSize.Y} window  •  vsync {(_opts.Vsync ? "on" : "off")}  •  shadows {(_opts.Shadows ? "on" : "off")}  •  {_session.Mobs.TotalMobs} mobs  •  near ≤ {_opts.NearLimit}",
            Renderer = renderer,
            GpuName = gpuName,
            GpuVendor = gpuVendor,
            GpuApi = gpuApi,
            Os = osName,
            ProcessorCount = SafeProbe(static () => OS.GetProcessorCount(), 0),
            GodotVersion = godotVersion,
            ReportPath = reportPath,
            Notes = new List<string>
            {
                "avgFps = counted rendered frames / sample seconds at the real renderer (no synthetic timer).",
                "low1Fps = 1000 / mean frame time of the slowest 1% frames.",
                "loadSeconds = seconds from engine start to the first fully ready presented frame (includes engine boot and load); loadWorkSeconds excludes engine boot.",
                "vsync is off by default so FPS is not capped at the monitor refresh rate; the benchmark scene uses a fixed deterministic orbit.",
                "passed = avgFps >= 60 AND loadSeconds <= 5 AND the actual window is at least 3440x1440, so a smaller monitor cannot pass the gate.",
                "timer precision limits very short --duration runs; keep the default 20 s for an official result.",
            },
        };

        _result = result;
        string pretty = JsonSerializer.Serialize(result, PrettyJson);
        string compact = JsonSerializer.Serialize(result, CompactJson);
        try
        {
            string? dir = Path.GetDirectoryName(reportPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(reportPath, pretty);
            _wroteReport = true;
        }
        catch (Exception ex)
        {
            GD.PushWarning($"Camp Check benchmark could not write {reportPath}: {ex.Message}");
        }

        GD.Print($"Camp Check benchmark complete: avgFps={avgFps.ToString("0.00", CultureInfo.InvariantCulture)} " +
                 $"low1Fps={low1Fps.ToString("0.00", CultureInfo.InvariantCulture)} load={_session.LoadSeconds.ToString("0.000", CultureInfo.InvariantCulture)}s " +
                 $"passed={(result.Passed ? "true" : "false")} report={( _wroteReport ? reportPath : "not written")}");
        GD.Print("BENCHMARK_RESULT " + compact);
        Console.WriteLine("BENCHMARK_RESULT " + compact);

        _session.Hud.ShowBenchmarkResult(result);
        if (!_opts.NoQuit && _opts.QuitDelay <= 0.01f) GetTree().Quit(0);
    }

    private static T SafeProbe<T>(Func<T> probe, T fallback)
    {
        try { return probe(); }
        catch { return fallback; }
    }
}
