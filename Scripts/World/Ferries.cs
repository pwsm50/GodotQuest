using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The boats, moored where EverQuest's boats waited at their piers. They do not sail: a click takes the player to the next pier.
/// </summary>
public partial class Ferries : Node3D
{
    internal sealed record Moored(Ferry Def, Vector3 Dock, Transform3D Place);

    internal IReadOnlyList<Moored> All => _all;
    /// <summary>The ship without its mast and sail.</summary>
    internal static readonly Aabb Hull = new(-131, -4, -34, 262, 44, 68);
    private readonly List<Moored> _all = new();

    internal Ferries(EqZoneMapper mapper, string assetsRoot, IEnumerable<Ferry> boats, float unitScale)
    {
        Name = "Ferries";
        foreach (Ferry boat in boats)
        {
            Vector3 at = mapper.ToWorld(boat.At[0], boat.At[1], boat.At[2]), dock = mapper.ToWorld(boat.Dock[0], boat.Dock[1], boat.Dock[2]);
            // The model's length runs along its x axis, and the ship lies alongside its pier. The model is drawn in EverQuest units.
            float alongside = MathF.Atan2(dock.X - at.X, dock.Z - at.Z);
            var place = new Transform3D(new Basis(Vector3.Up, alongside).Scaled(Vector3.One * (unitScale * .1f)), at);
            string path = Path.Combine(assetsRoot, "world", "ship", "Characters", "ship.gltf");
            _all.Add(new Moored(boat, dock, place));
            if (EqGltfLoader.LoadScene(path, 0, null, null, out string error) is not { } scene) { GD.PushWarning($"EverQuest: {boat.Name} has no model: {error}"); continue; }
            var berth = new Node3D { Name = boat.Name, Transform = place };
            berth.AddChild(scene);
            AddChild(berth);
        }
    }

    /// <summary>The boat under the pointer, unless something stands in front of it.</summary>
    internal Moored? Pick(Camera3D camera, Vector2 screen)
    {
        Vector3 origin = camera.ProjectRayOrigin(screen), ray = camera.ProjectRayNormal(screen);
        float far = camera.Far;
        using var query = PhysicsRayQueryParameters3D.Create(origin, origin + ray * far, 1);
        var wall = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (wall.Count != 0) far = origin.DistanceTo(wall["position"].AsVector3());
        return Hit(origin, ray, far);
    }

    internal Moored? Hit(Vector3 origin, Vector3 ray, float far)
    {
        foreach (Moored boat in _all)
        {
            Transform3D toBoat = boat.Place.AffineInverse();
            if (Hull.HasPoint(toBoat * origin) || Hull.IntersectsSegment(toBoat * origin, toBoat * (origin + ray * far))) return boat;
        }
        return null;
    }
}
