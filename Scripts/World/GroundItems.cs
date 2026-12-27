using CampCheck.Game.Quests;
using Godot;

namespace CampCheck.World;

/// <summary>Quest items that lie in the world. EverQuest shows each item's own model. Here a small bag stands for all of them.</summary>
public partial class GroundItems : Node3D
{
    private const float Radius = .22f, ClickRadius = .55f, NameMeters = 14f;
    private readonly Dictionary<GroundThing, Node3D> _shown = new();
    private readonly SphereMesh _bag = new()
    {
        Radius = Radius, Height = Radius * 1.5f, RadialSegments = 16, Rings = 8,
        Material = new StandardMaterial3D { AlbedoColor = new Color(.42f, .29f, .17f), Roughness = .95f, EmissionEnabled = true, Emission = new Color(.16f, .11f, .05f) },
    };

    internal void Show(GroundThing thing, string name, Vector3 at)
    {
        var node = new MeshInstance3D { Name = "GroundItem", Mesh = _bag, Position = at + Vector3.Up * Radius * .7f, VisibilityRangeEnd = 120f };
        node.AddChild(new Label3D
        {
            Text = name, Position = Vector3.Up * .45f, FontSize = 40, PixelSize = .005f, OutlineSize = 10,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, VisibilityRangeEnd = NameMeters,
        });
        AddChild(node);
        _shown[thing] = node;
    }

    internal void Hide(GroundThing thing)
    {
        if (_shown.Remove(thing, out var node)) node.QueueFree();
    }

    internal Vector3? PlaceOf(GroundThing thing) => _shown.TryGetValue(thing, out var node) ? node.GlobalPosition : null;

    /// <summary>The item under the pointer, unless a wall hides it.</summary>
    internal GroundThing? Pick(Camera3D camera, Vector2 screen)
    {
        Vector3 origin = camera.ProjectRayOrigin(screen), ray = camera.ProjectRayNormal(screen);
        float far = camera.Far;
        using var query = PhysicsRayQueryParameters3D.Create(origin, origin + ray * far, 1);
        var wall = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (wall.Count != 0) far = origin.DistanceTo(wall["position"].AsVector3()) + ClickRadius;
        GroundThing? best = null;
        foreach (var (thing, node) in _shown)
        {
            Vector3 to = node.GlobalPosition - origin;
            float along = to.Dot(ray);
            if (along <= 0f || along > far || (to - ray * along).Length() > ClickRadius) continue;
            (best, far) = (thing, along);
        }
        return best;
    }
}
