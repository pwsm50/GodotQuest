using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// In a joined zone each of the old zones keeps its own light, air, treetops and weather. What is on screen is that of the
/// place the camera is at, and near a border a mixture of both sides. docs/reference/joined-zones.md
/// </summary>
internal sealed partial class ZoneSky
{
    /// <summary>How far from a border, in EverQuest's units, only one side counts: about 60 meters, some ten seconds of running.</summary>
    private const float Mixed = 200f;

    /// <param name="Code">What <see cref="Weather"/> knows it by.</param>
    private sealed record Area(string Code, ZoneMood Mood, ZonePart? Part);

    private readonly Area[] _areas;
    private readonly float[] _shares;
    private int _main;
    private readonly SeaFog? _seaFog;
    /// <summary>How deep the camera is in <see cref="SeaFog"/>, up to 1.</summary>
    private float _atSea;
    private Vector3 _mixedAt = Vector3.Inf;

    /// <summary>The old zone that counts most here, for <see cref="Weather"/>. In any other zone it is that zone.</summary>
    internal string WeatherArea => _areas[_main].Code;
    /// <summary>The mood of the place on screen.</summary>
    internal ZoneMood Mood => _areas[_main].Mood;
    private bool Has(StormKind storm) => Array.Exists(_areas, a => a.Mood.Storm == storm);
    /// <summary>The clouds of one zone have one pattern, or they would jump at a border.</summary>
    private int Clouds => Array.Find(_areas, a => a.Mood.Sky != 0)?.Mood.Sky ?? 0;
    /// <summary>How bright the zone is here, see <see cref="ZoneMood.Light"/>.</summary>
    private float Brightly => Sum(a => a.Mood.Light);

    private static Area[] AreasOf(string zone) => JoinedZones.Find(zone) is { } joined
        ? [.. joined.Parts.Select(p => new Area(JoinedZones.AreaOf(zone, p.Code), ZoneMood.Of(p.Code), p))]
        : [new(zone, ZoneMood.Of(zone), null)];

    private float Sum(Func<Area, float> of)
    {
        float sum = 0f;
        for (int i = 0; i < _areas.Length; i++) if (_shares[i] > 0f) sum += _shares[i] * of(_areas[i]);
        return sum;
    }

    /// <summary>How much each area counts at a place of the world, all together 1.</summary>
    private static void Share(Area[] areas, Vector3 at, float[] shares)
    {
        float x = at.Z / .3048f, y = -at.X / .3048f, all = 0f;
        for (int i = 0; i < areas.Length; i++)
        {
            float away = areas[i].Part is { } part ? Away(part.Lands, x, y) : 0f;
            all += shares[i] = Mathf.Max(0f, 1f - away / Mixed);
        }
        for (int i = 0; i < shares.Length; i++) shares[i] /= all;
    }

    private static float Away(Land[] lands, float x, float y) =>
        lands.Min(l => new Vector2(Mathf.Max(0f, Mathf.Max(l.MinX - x, x - l.MaxX)), Mathf.Max(0f, Mathf.Max(l.MinY - y, y - l.MaxY))).Length());

    /// <summary>How deep a place of the world is in the fog of a sea. It comes and goes slowly, over some twenty seconds of running.</summary>
    internal static float AtSea(SeaFog? fog, Vector3 at) => fog == null ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.Clamp(1f - Away(fog.Lands, at.Z / .3048f, -at.X / .3048f) / fog.Edge, 0f, 1f));

    /// <summary>For the checks: how much each old zone counts at a place.</summary>
    internal static Dictionary<string, float> SharesForTest(string zone, Vector3 at)
    {
        var areas = AreasOf(zone);
        var shares = new float[areas.Length];
        Share(areas, at, shares);
        return areas.Zip(shares).ToDictionary(a => a.First.Part?.Code ?? zone, a => a.Second);
    }

    /// <summary>Finds out where the camera is. A teleport shows at once.</summary>
    private void Locate()
    {
        if (_areas.Length == 1 || GetViewport()?.GetCamera3D() is not { } eye || !eye.IsInsideTree()) return;
        var at = eye.GlobalPosition;
        if (at.DistanceSquaredTo(_mixedAt) > 400f) _wait = 0;
        if (_wait > 0) return;
        _mixedAt = at;
        Share(_areas, at, _shares);
        _main = Array.IndexOf(_shares, _shares.Max());
        _atSea = AtSea(_seaFog, at);
    }

    /// <summary>
    /// What falls here. Of two kinds, such as snow on one side of a border and rain on the other, each ends where the other begins.
    /// </summary>
    private WeatherNow WhatFalls()
    {
        if (_areas.Length == 1) return Weather.At(_zone);
        Span<float> much = stackalloc float[4], force = stackalloc float[4], rage = stackalloc float[4];
        for (int i = 0; i < _areas.Length; i++)
        {
            if (_shares[i] <= 0f || Weather.At(_areas[i].Code) is not { Strength: > 0f } falls) continue;
            float part = _shares[i] * falls.Strength;
            much[(int)falls.Kind] += part;
            force[(int)falls.Kind] += part * falls.Force;
            rage[(int)falls.Kind] += _shares[i] * falls.Rage;
        }
        int most = 0;
        for (int k = 1; k < 4; k++) if (much[k] > much[most]) most = k;
        if (much[most] <= 0f) return default;
        float others = 0f;
        for (int k = 1; k < 4; k++) if (k != most) others += much[k];
        float left = Mathf.Max(0f, 1f - others / much[most]);
        return new((Falling)most, force[most] / much[most], much[most] * left, rage[most] * left);
    }

    /// <summary>The look of the place, from all areas that count here.</summary>
    private SkyLook Looks()
    {
        SkyLook? look = null;
        float sum = 0f;
        for (int i = 0; i < _areas.Length; i++)
        {
            if (_shares[i] <= 0f) continue;
            var (code, mood, _) = _areas[i];
            var own = SkyLook.Of(mood, _pinned ? mood.Hour ?? 13f : mood.HourNow, Tamed(_pinned ? Measured : Weather.At(code)));
            sum += _shares[i];
            look = look is { } known ? known.Toward(own, _shares[i] / sum) : own;
        }
        return _atSea > 0f ? look!.Value.In(_seaFog!.Density, _atSea) : look!.Value;
    }

    /// <summary>The dark air at the treetops here, and how much of it there is: it thins out on the way out of the forest.</summary>
    private (ZoneMood.Crowns Crowns, float Share)? Crowns()
    {
        float share = 0f, from = 0f, closed = 0f;
        for (int i = 0; i < _areas.Length; i++)
        {
            if (_areas[i].Mood.Canopy is not { } own || _shares[i] <= 0f) continue;
            share += _shares[i];
            from += _shares[i] * own.From;
            closed += _shares[i] * own.Closed;
        }
        return share > 0f ? (new(from / share, closed / share, 1f), share) : null;
    }
}
