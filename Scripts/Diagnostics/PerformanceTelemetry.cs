using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Diagnostics;

/// <summary>Rolling frame-time samples for the diagnostics report (average, 1% low, min/max and percentiles).</summary>
public sealed class PerformanceTelemetry
{
    private const int Capacity = 7200;
    private readonly double[] _frameMs = new double[Capacity];
    private int _next;
    private int _count;
    private double _sessionSeconds;
    private double _worstFrameMs;
    private long _frames;

    public double CurrentFps { get; private set; }
    public double SessionSeconds => _sessionSeconds;
    public long Frames => _frames;
    public int SampleCount => _count;

    public void Sample(double deltaSeconds)
    {
        if (deltaSeconds <= 0.0 || double.IsNaN(deltaSeconds) || double.IsInfinity(deltaSeconds)) return;
        double ms = deltaSeconds * 1000.0;
        _frameMs[_next] = ms;
        _next = (_next + 1) % Capacity;
        if (_count < Capacity) _count++;
        _sessionSeconds += deltaSeconds;
        _frames++;
        if (ms > _worstFrameMs) _worstFrameMs = ms;
        CurrentFps = EngineFps(deltaSeconds);
    }

    private static double EngineFps(double deltaSeconds) => deltaSeconds > 0.0 ? 1.0 / deltaSeconds : 0.0;

    public string FormatLines()
    {
        if (_count == 0)
            return "Telemetry: no frame samples yet (engine reports " + Godot.Engine.GetFramesPerSecond().ToString("0.0") + " FPS).";
        var samples = new double[_count];
        double sum = 0.0;
        double max = 0.0;
        for (int i = 0; i < _count; i++)
        {
            double ms = _frameMs[i];
            samples[i] = ms;
            sum += ms;
            if (ms > max) max = ms;
        }
        Array.Sort(samples);
        double avgMs = sum / _count;
        double avgFps = avgMs > 0.0 ? 1000.0 / avgMs : 0.0;
        double p50 = Percentile(samples, 0.50);
        double p95 = Percentile(samples, 0.95);
        double p99 = Percentile(samples, 0.99);
        double low1Fps = p99 > 0.0 ? 1000.0 / p99 : 0.0;
        double minFps = max > 0.0 ? 1000.0 / max : 0.0;
        double maxFps = samples[0] > 0.0 ? 1000.0 / samples[0] : 0.0;
        return string.Join("\n", new[]
        {
            $"Telemetry samples: {_count} frames over {sum / 1000.0:0.00} s (session uptime {_sessionSeconds:0.0} s, total frames {_frames})",
            $"Average FPS: {avgFps:0.0}",
            $"1% low FPS: {low1Fps:0.0}",
            $"Min / max FPS in samples: {minFps:0.0} / {maxFps:0.0}",
            $"Frame time avg / median / p95 / p99 / worst: {avgMs:0.00} / {p50:0.00} / {p95:0.00} / {p99:0.00} / {max:0.00} ms",
        });
    }

    private static double Percentile(double[] sorted, double q)
    {
        if (sorted.Length == 0) return 0.0;
        int index = (int)Math.Ceiling(q * sorted.Length) - 1;
        return sorted[Math.Clamp(index, 0, sorted.Length - 1)];
    }
}
