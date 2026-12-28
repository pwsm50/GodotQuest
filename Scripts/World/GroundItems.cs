using CampCheck.Game.Quests;
using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Items that lie in the world, each with the model that EverQuest gives it. Most have none and are a small pouch there too.
/// Without the EverQuest files a round bag stands for all of them.
/// </summary>
public partial class GroundItems : Node3D
{
    /// <summary>Meters for one of EverQuest's feet, as for the hands that hold the same models.</summary>
    private const float Foot = .36f, Smallest = .28f, Flat = .6f;
    private const float Radius = .22f, ClickRadius = .55f, NameMeters = 14f;
    private readonly Dictionary<GroundThing, Node3D> _shown = new();
    private readonly SphereMesh _bag = new()
    {
        Radius = Radius, Height = Radius * 1.5f, RadialSegments = 16, Rings = 8,
        Material = new StandardMaterial3D { AlbedoColor = new Color(.42f, .29f, .17f), Roughness = .95f, EmissionEnabled = true, Emission = new Color(.16f, .11f, .05f) },
    };

    /// <param name="name">Stands over it. Empty for none.</param>
    /// <param name="model">A copy of the item's own model, or null for the bag.</param>
    internal void Show(GroundThing thing, string name, Vector3 at, Node3D? model)
    {
        var node = new Node3D { Name = "GroundItem", Position = at + Vector3.Up * Radius * .7f };
        node.AddChild(model != null ? Laid(model, at) : new MeshInstance3D { Mesh = _bag, VisibilityRangeEnd = 120f });
        if (name != "") node.AddChild(new Label3D
        {
            Text = name, Position = Vector3.Up * .45f, FontSize = 40, PixelSize = .005f, OutlineSize = 10,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, VisibilityRangeEnd = NameMeters,
        });
        AddChild(node);
        _shown[thing] = node;
    }

    /// <summary>Puts a model flat on the ground, turned some way that stays the same for the place.</summary>
    private static Node3D Laid(Node3D model, Vector3 at)
    {
        // Nobody holds this torch, so it is out, and an epic weapon sleeps.
        foreach (string part in new[] { "Flame", "Effect" })
            if (model.GetNodeOrNull(part) is { } glow) { model.RemoveChild(glow); glow.QueueFree(); }
        var turned = new Node3D { Name = "Laid" };
        turned.AddChild(model);
        var bounds = EqWeaponModels.MeasureBounds(model);
        // A shield or a blade that stands on its edge falls over.
        var size = bounds.Size;
        if (size.X < Flat * Mathf.Min(size.Y, size.Z)) model.Transform = new Transform3D(new Basis(Vector3.Back, Mathf.Pi / 2f), Vector3.Zero) * model.Transform;
        else if (size.Z < Flat * Mathf.Min(size.X, size.Y)) model.Transform = new Transform3D(new Basis(Vector3.Right, -Mathf.Pi / 2f), Vector3.Zero) * model.Transform;
        bounds = EqWeaponModels.MeasureBounds(model);
        float longest = Mathf.Max(bounds.Size.X, Mathf.Max(bounds.Size.Y, bounds.Size.Z));
        if (longest <= .001f) return turned;
        // A ring or a gem would be lost in the grass at its true size.
        float scale = Foot * Mathf.Max(1f, Smallest / (longest * Foot));
        model.Scale *= scale;
        var middle = bounds.GetCenter();
        model.Position = new Vector3(-middle.X, -bounds.Position.Y, -middle.Z) * scale + Vector3.Down * Radius * .7f;
        turned.Rotation = new Vector3(0f, (at.X * 12.9898f + at.Z * 78.233f) % Mathf.Tau, 0f);
        foreach (var part in NearMobTemplate.FindAll<GeometryInstance3D>(turned)) part.VisibilityRangeEnd = 120f;
        return turned;
    }

    /// <summary>The space that a thing takes up in the world.</summary>
    internal Aabb BoxOf(GroundThing thing)
        => _shown.TryGetValue(thing, out var node) ? GlobalTransform * EqWeaponModels.MeasureBounds(node) : new();

    internal IEnumerable<string> WordsOf(GroundThing thing) => _shown[thing].FindChildren("*", "Label3D", true, false).OfType<Label3D>().Select(l => l.Text);

    internal string? ModelOf(GroundThing thing)
        => _shown.TryGetValue(thing, out var node) && node.GetNodeOrNull("Laid") is { } laid ? laid.GetChild(0).GetMeta("eq_code").AsString() : null;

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
