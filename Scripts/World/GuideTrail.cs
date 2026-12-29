using CampCheck.Game.Tracking;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The wisp of light that leads to the creature the player follows, or else to their waypoint. The way is found and its mesh built on another thread, and only when
/// one of the two has moved enough. In between the graphics card animates it.
/// </summary>
internal sealed partial class GuideTrail : Node3D
{
    private const float Speed = 10, Gap = 38, WaitSeconds = 1.2f;
    /// <summary>Half widths: a wide veil and the threads that wind around it.</summary>
    private static readonly float[] Strands = [.34f, .036f, .026f, .03f, .02f];
    private const int Fine = 3;
    private readonly WorldSession _world;
    private readonly GuideFinder _finder = new();
    private readonly ShaderMaterial _light = new() { Shader = GD.Load<Shader>("res://Shaders/guide.gdshader"), RenderPriority = 3 };
    private readonly MeshInstance3D _ribbon;
    private readonly OmniLight3D _lamp;
    private Task<Found>? _search;
    private Vector3[] _way = [];
    private string? _id, _sought;
    private Vector3 _end;
    private float _offset, _progress, _strength, _wait, _look;
    private double _clock;
    private int _at;
    private bool _short;

    private sealed record Found(Vector3[] Way, ArrayMesh? Mesh, float Offset, double Milliseconds, bool Arrived, bool Short, Vector3 End);
    /// <summary>Where to lead. A new id is a new way.</summary>
    /// <param name="Floors">Other heights there that will do, for a place on the map.</param>
    internal readonly record struct Goal(string Id, Vector3 At, IReadOnlyList<float>? Floors = null);

    internal IReadOnlyList<Vector3> WayForTest => _way;
    internal bool Arrived { get; private set; }
    /// <summary>What the way shown leads to, and the exact end of a way that arrives.</summary>
    internal string? GoalId => _id;
    internal Vector3 End { get; private set; }
    internal double SearchMs { get; private set; }
    internal bool Glowing => _ribbon.Visible;
    internal int Searches { get; private set; }

    internal GuideTrail(WorldSession world)
    {
        _world = world;
        Name = "GuideTrail";
        _light.SetShaderParameter("speed", Speed);
        _light.SetShaderParameter("gap", Gap);
        _ribbon = new MeshInstance3D { MaterialOverride = _light, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, ExtraCullMargin = 2, Visible = false };
        _lamp = new OmniLight3D { LightColor = new Color(.55f, .9f, 1), OmniRange = 5.5f, LightEnergy = 0, ShadowEnabled = false, Visible = false };
        AddChild(_ribbon);
        AddChild(_lamp);
    }

    internal void Tick(float seconds, Goal? target, Vector3 feet)
    {
        string? id = target?.Id;
        if (id == null && !_ribbon.Visible && _search == null) return;
        _clock += seconds;
        _wait -= seconds;
        if (_search is { IsCompleted: true } done)
        {
            _search = null;
            if (done.IsCompletedSuccessfully && done.Result.Mesh is { } mesh && _sought == id) Take(done.Result, mesh);
            else if (done.IsFaulted) GD.PushWarning("EverQuest: no guide path: " + done.Exception!.InnerException?.Message);
        }
        if (target is { } to && _search == null && _wait <= 0 && _world.MapTask is { IsCompletedSuccessfully: true } map)
        {
            // The beginning of a way that is too long leads on once the player has come near its end.
            if (_id != id || _way.Length == 0 || to.At.DistanceTo(_end) > 4 || Astray(feet) > 6 || _short && _way.Length - _at < 60) Search(map.Result, to, feet);
        }
        bool wanted = id != null && _id == id && _way.Length > 1;
        _strength = Mathf.MoveToward(_strength, wanted ? 1 : 0, seconds * 1.6f);
        _ribbon.Visible = _strength > 0 && _way.Length > 1;
        if (!_ribbon.Visible) { _lamp.Visible = false; if (id == null) (_way, _id) = ([], null); return; }

        _look -= seconds;
        if (_look <= 0) { _look = .1f; Advance(feet); }
        _light.SetShaderParameter("clock", (float)(_clock % (Gap * 1000)));
        _light.SetShaderParameter("strength", _strength);
        // The head of the nearest wave lights the ground around it.
        float now = _offset + _progress, head = now + (float)Mathf.PosMod(_clock * Speed - now, Gap), last = _offset + (_way.Length - 1) * .7f;
        float glow = MathF.Min(1, (head - now) / 3) * Mathf.Clamp((last - head) / 3, 0, 1) * Mathf.Clamp((now + Gap - head) / 4, 0, 1);
        _lamp.Visible = glow > .02f;
        if (_lamp.Visible)
        {
            float spot = (head - _offset) / .7f;
            int i = Math.Clamp((int)spot, 0, _way.Length - 2);
            _lamp.Position = _way[i].Lerp(_way[i + 1], spot - i) + Vector3.Up * .7f;
            _lamp.LightEnergy = .8f * glow * _strength;
        }
    }

    private void Take(Found found, ArrayMesh mesh)
    {
        _ribbon.Mesh = mesh;
        if (_id != _sought) _strength = 0;
        (_way, _offset, _id, _at, _progress, SearchMs, Arrived, _short, End) = (found.Way, found.Offset, _sought, 0, 0, found.Milliseconds, found.Arrived, found.Short, found.End);
        _light.SetShaderParameter("finish", _offset + (_way.Length - 1) * .7f);
        _light.SetShaderParameter("progress", _offset);
    }

    private void Search(ZoneMap map, Goal to, Vector3 feet)
    {
        var (id, goal, floors) = to;
        (_sought, _end, _wait) = (id, goal, WaitSeconds);
        Searches++;
        // The numbers run on from the way before, so the waves do not jump.
        float offset = _id == id ? _offset + _progress : 0;
        var stop = EngineWork.Closing;
        _search = EngineWork.Run(() =>
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var way = _finder.Find(map, feet, goal, (x, z, y) => _world.ClosestFloor(x, z, y, 2.5f), stop, floors);
            // A place on the map can be far off, with a way that first leads somewhere else.
            if (floors != null && !_finder.Arrived && !_finder.GaveUp) way = _finder.Find(map, feet, goal, (x, z, y) => _world.ClosestFloor(x, z, y, 2.5f), stop, floors, everywhere: true);
            return new Found(way, way.Length < 2 ? null : Weave(way, offset), offset, clock.Elapsed.TotalMilliseconds, _finder.Arrived, floors != null && _finder.GaveUp, _finder.End);
        });
    }

    /// <summary>Follows the player along the way, so that what lies behind them goes out.</summary>
    private void Advance(Vector3 feet)
    {
        float least = float.MaxValue;
        int best = _at;
        for (int i = Math.Max(0, _at - 12); i < Math.Min(_way.Length, _at + 40); i++)
            if (_way[i].DistanceSquaredTo(feet) is var d && d < least) (least, best) = (d, i);
        _at = best;
        _progress = _at * .7f;
        _light.SetShaderParameter("progress", _offset + _progress);
    }

    private float Astray(Vector3 feet) => _way.Length == 0 ? float.MaxValue : _way[_at].DistanceTo(feet);

    private static ArrayMesh Weave(Vector3[] way, float offset)
    {
        var random = new Random(7);
        // Finer steps than the way itself has, or its corners would show close up.
        int fine = (way.Length - 1) * Fine + 1, motes = way.Length * 3, ribbon = fine * 2 * Strands.Length;
        var line = new Vector3[fine];
        for (int i = 0; i < fine; i++)
        {
            int k = Math.Min(i / Fine, way.Length - 2);
            line[i] = way[k].CubicInterpolate(way[k + 1], way[Math.Max(k - 1, 0)], way[Math.Min(k + 2, way.Length - 1)], i / (float)Fine - k);
        }
        var at = new Vector3[ribbon + motes * 4];
        var ahead = new Vector3[at.Length];
        var uv = new Vector2[at.Length];
        var uv2 = new Vector2[at.Length];
        var index = new List<int>((fine - 1) * 6 * Strands.Length + motes * 6);
        int v = 0;
        for (int s = 0; s < Strands.Length; s++)
            for (int i = 0; i < fine; i++)
            {
                var forward = (line[Math.Min(i + 1, fine - 1)] - line[Math.Max(i - 1, 0)]).Normalized();
                for (int k = -1; k <= 1; k += 2)
                {
                    at[v] = line[i];
                    ahead[v] = forward;
                    uv[v] = new(k, offset + i * .7f / Fine);
                    uv2[v++] = new(s, Strands[s]);
                }
                if (i > 0) index.AddRange([v - 4, v - 3, v - 2, v - 2, v - 3, v - 1]);
            }
        for (int m = 0; m < motes; m++)
        {
            int i = random.Next(way.Length);
            float seed = (float)random.NextDouble();
            for (int k = 0; k < 4; k++)
            {
                at[v] = way[i];
                ahead[v] = (way[Math.Min(i + 1, way.Length - 1)] - way[Math.Max(i - 1, 0)]).Normalized();
                uv[v] = new(k % 2 * 2 - 1, offset + i * .7f);
                uv2[v++] = new(10 + seed, k / 2 * 2 - 1);
            }
            index.AddRange([v - 4, v - 3, v - 2, v - 2, v - 3, v - 1]);
        }
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = at;
        arrays[(int)Mesh.ArrayType.Normal] = ahead;
        arrays[(int)Mesh.ArrayType.TexUV] = uv;
        arrays[(int)Mesh.ArrayType.TexUV2] = uv2;
        arrays[(int)Mesh.ArrayType.Index] = index.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}
