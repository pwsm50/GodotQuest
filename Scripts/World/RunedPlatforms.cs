using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The teleport platforms of the Plane of Sky. ZoneDoors draws EverQuest's own model where the
/// installation has it. Otherwise these are stand-ins at its places: a low stone disc with a glowing ring of runes.
/// </summary>
public partial class RunedPlatforms : Node3D
{
    internal const float Radius = 2.4f;
    private const float Thickness = .16f;
    /// <summary>A model and a stand-in this close are the same platform.</summary>
    internal const float SameMeters = 5f;

    /// <summary>A platform in the world. At is the middle of its top, Landing where the player stands afterwards.</summary>
    internal sealed record Placed(RunedPlatform Def, Vector3 At, Vector3 Landing, float LandingYaw, bool OnGround, bool LandsOnGround);

    private readonly List<Node3D> _discs = new();

    /// <summary>Takes away the stand-in where EverQuest's own platform stands.</summary>
    internal void Hide(Vector3 model)
    {
        for (int i = 0; i < _all.Count; i++)
            if (_all[i].At.DistanceTo(model) < SameMeters) _discs[i].Visible = false;
    }

    internal IReadOnlyList<Placed> All => _all;
    private readonly List<Placed> _all = new();

    /// <param name="floor">The closest floor to a point within a reach, or NaN.</param>
    internal RunedPlatforms(EqZoneMapper mapper, Func<Vector3, float, float> floor)
    {
        Name = "RunedPlatforms";
        var stone = new StandardMaterial3D { AlbedoColor = new Color(.36f, .37f, .42f), Roughness = .9f };
        var slab = new CylinderMesh { TopRadius = Radius, BottomRadius = Radius * 1.06f, Height = Thickness, RadialSegments = 40, Rings = 1, Material = stone };
        var runes = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/runes.gdshader") };
        var top = new PlaneMesh { Size = Vector2.One * Radius * 2f, Material = runes };
        foreach (RunedPlatform def in SkyPlatforms.All)
        {
            Vector3 at = mapper.ToWorld(def.X, def.Y, def.Z), to = mapper.ToWorld(def.ToX, def.ToY, def.ToZ);
            // The model's origin lies above or below the ground it stands on, by an amount nobody recorded.
            float ground = Near(floor, at, 4f, 12f), landing = Near(floor, to, 3f, 15f);
            bool stands = !float.IsNaN(ground), lands = !float.IsNaN(landing);
            if (stands) at.Y = ground;
            if (lands) to.Y = landing;
            at.Y += Thickness;
            to.Y += .05f;
            _all.Add(new Placed(def, at, to, def.ToHeading * MathF.Tau / 512f - MathF.PI / 2f, stands, lands));

            var disc = new MeshInstance3D { Name = $"To {def.To}", Mesh = slab, Position = at + Vector3.Down * Thickness / 2f };
            disc.AddChild(new MeshInstance3D { Mesh = top, Position = Vector3.Up * (Thickness / 2f + .012f), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            _discs.Add(disc);
            AddChild(disc);
        }
    }

    private static float Near(Func<Vector3, float, float> floor, Vector3 at, float reach, float wide)
        => floor(at, reach) is var close && !float.IsNaN(close) ? close : floor(at, wide);

    /// <summary>The platform under the pointer, unless the ground hides it.</summary>
    internal Placed? Pick(Camera3D camera, Vector2 screen)
    {
        Vector3 origin = camera.ProjectRayOrigin(screen), ray = camera.ProjectRayNormal(screen);
        float far = camera.Far;
        using var query = PhysicsRayQueryParameters3D.Create(origin, origin + ray * far, 1);
        var wall = GetWorld3D().DirectSpaceState.IntersectRay(query);
        // The disc lies on the ground, so the ground right behind it does not count.
        if (wall.Count != 0) far = origin.DistanceTo(wall["position"].AsVector3()) + .6f;
        return Hit(origin, ray, far);
    }

    internal Placed? Hit(Vector3 origin, Vector3 ray, float far)
    {
        Placed? best = null;
        if (MathF.Abs(ray.Y) < 1e-4f) return null;
        foreach (Placed platform in _all)
        {
            float t = (platform.At.Y - origin.Y) / ray.Y;
            if (t <= 0f || t >= far || (origin + ray * t).DistanceTo(platform.At) > Radius) continue;
            (best, far) = (platform, t);
        }
        return best;
    }
}
