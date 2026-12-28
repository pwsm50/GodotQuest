using Godot;

namespace CampCheck.World;

/// <summary>
/// The hot air over the fires of a zone. Only what is near enough to be seen is switched on: a zone has hundreds, and Godot
/// charges for each that could be drawn, 1.5 ms a frame in the Plane of Knowledge, even with none of them in view.
/// </summary>
internal sealed partial class HotAirs : Node3D
{
    private const float Often = .1f;
    private readonly List<(MeshInstance3D Air, Vector3 At, float Until)> _all = new();
    private double _wait;

    internal int Count => _all.Count;
    internal int Near => _all.Count(a => a.Air.Visible);

    internal void Add(Transform3D place, ArrayMesh mesh)
    {
        var air = new MeshInstance3D { Mesh = mesh, Transform = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Visible = false };
        // Farther off its ripples are about a pixel.
        _all.Add((air, place.Origin, 4 + 40 * MathF.Max(place.Basis.X.Length(), place.Basis.Z.Length())));
        AddChild(air);
    }

    public override void _Process(double delta)
    {
        if ((_wait -= delta) > 0) return;
        _wait = Often;
        if (GetViewport()?.GetCamera3D() is not { } camera) return;
        var eye = ToLocal(camera.GlobalPosition);
        foreach (var (air, at, until) in _all)
        {
            bool near = at.DistanceSquaredTo(eye) < until * until;
            if (air.Visible != near) air.Visible = near;
        }
    }
}
