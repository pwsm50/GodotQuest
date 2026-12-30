using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The ball of water in the Temple of Cazic-Thule, where the Avatar of Fear waits. Takes the painted ball out of the zone and puts a round
/// one of clear, glinting water in its place, which lights the room. Only a picture: one swims in it as before, and each player's game
/// draws its own. docs/reference/water.md, "The orb of Cazic-Thule".
/// </summary>
internal sealed partial class CrystalOrb
{
    [GeneratedRegex(@"^(d|t\d+)_grnwtr1$")]
    private static partial Regex Name();

    private const string Zone = "cazicthule";
    private const int Around = 96, Up = 48;
    private readonly HashSet<int> _ids = [];
    private Vector3 _low = Vector3.Inf, _high = -Vector3.Inf;

    internal CrystalOrb(ZoneCacheMeta meta, string zone)
    {
        if (zone == Zone) _ids = [.. meta.Materials.Where(m => Name().IsMatch(m.Name.Trim().ToLowerInvariant())).Select(m => m.Id)];
    }

    /// <summary>True when the surface belongs to the ball and must not be drawn with the zone. The same painting is on level pools, which stay.</summary>
    internal bool Take(MeshSurfaceData s)
    {
        if (_ids.Count == 0 || !_ids.Contains(s.MaterialId) || s.VertexCount == 0) return false;
        Vector3 low = Vector3.Inf, high = -Vector3.Inf;
        for (int v = 0; v < s.VertexCount; v++)
        {
            var at = FireVolumes.At(s, v);
            (low, high) = (low.Min(at), high.Max(at));
        }
        if (high.Y - low.Y < .1f) return false;
        (_low, _high) = (_low.Min(low), _high.Max(high));
        return true;
    }

    /// <summary>Puts the orb into the zone it was taken from. Does nothing in every other zone.</summary>
    internal void Hang(ZoneRenderer zone)
    {
        var size = _high - _low;
        // A piece of the zone, as behind character select, can hold a part of it only.
        if (_ids.Count == 0 || !_low.IsFinite() || size.Y < 5f || size.X < size.Y || size.Z < size.Y) return;
        // The corners of the painted ball lie a little farther out than its flat sides, and so does the water in it.
        var reach = new Vector3(size.X * .52f, size.Y * .505f, size.Z * .52f);
        var look = FireVolumes.Material("crystal_orb");
        look.ResourceName = "crystal_orb";
        look.RenderPriority = 1; // over the sheets of water above it, which would hide it
        look.SetShaderParameter("reach", reach);
        var ball = new SphereMesh { Radius = 1f, Height = 2f, RadialSegments = Around, Rings = Up, Material = look };
        var node = new CrystalOrbNode(reach, look) { Name = "CrystalOrb", Position = (_low + _high) * .5f };
        node.AddChild(new MeshInstance3D { Name = "Ball", Mesh = ball, Scale = reach, Layers = LightShadows.ZoneLayer, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        node.Shine(new OmniLight3D
        {
            Name = "Glow", LightColor = new Color(.58f, 1f, .72f), OmniRange = reach.X * 4.6f, OmniAttenuation = .7f, LightSpecular = .6f, ShadowEnabled = false,
            DistanceFadeEnabled = true, DistanceFadeBegin = 140f, DistanceFadeLength = 40f,
        });
        zone.AddChild(node);
    }
}

/// <summary>The orb in the zone. Its light breathes slowly.</summary>
internal sealed partial class CrystalOrbNode(Vector3 reach, ShaderMaterial look) : Node3D
{
    private const float Energy = 11f;
    private OmniLight3D? _light;
    private double _time;

    internal Vector3 Reach => reach;

    internal void Shine(OmniLight3D light) => AddChild(_light = light);

    /// <summary>Whether a place in the world is inside.</summary>
    internal bool Holds(Vector3 world) => ((world - GlobalPosition) / reach).LengthSquared() < 1f;

    // The spikes around it throw shadows, as far as the player's settings have room for them. Whoever swims in it does not, or a big creature would darken the room.
    public override void _EnterTree() { if (_light != null) LightShadows.Carry(_light, this, bodies: false); }
    public override void _ExitTree() { if (_light != null) LightShadows.PutAway(_light); }

    public override void _Process(double delta)
    {
        _time += delta;
        float swell = .5f + .5f * MathF.Sin((float)(_time * .55));
        look.SetShaderParameter("swell", swell);
        if (_light != null) _light.LightEnergy = Energy * (.85f + .3f * swell);
    }
}
