using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

public partial class ContentWorldRenderer
{
    // Mouse hits depend only on the rendered camera. Tab keeps its own range and facing rules.
    internal SpawnedNpc? PickVisible(Camera3D camera, Vector2 mouse) => PickVisible(camera, mouse, out _);

    /// <param name="reach">How far away it was hit. The largest number when the mouse is only near it.</param>
    internal SpawnedNpc? PickVisible(Camera3D camera, Vector2 mouse, out float reach)
    {
        var (origin, ray, far) = Sight(camera, mouse);
        SpawnedNpc? best = null;
        SpawnedNpc? small = null;
        float nearest = far, padding = 6f;
        var right = camera.GlobalBasis.X;
        var up = camera.GlobalBasis.Y;
        foreach (var actor in _actors.Values)
        {
            if (!actor.Npc.IsAlive || !actor.Holder.IsVisibleInTree()) continue;
            if (actor.Label.Visible)
            {
                // Label3D billboards face the camera, regardless of the actor's yaw.
                var toLabel = actor.Label.GlobalPosition - origin;
                float t = toLabel.Dot(camera.GlobalBasis.Z) / ray.Dot(camera.GlobalBasis.Z);
                var offset = ray * t - toLabel;
                var bounds = actor.Label.GetAabb();
                if (t > 0 && t < nearest && new Rect2(bounds.Position.X,bounds.Position.Y,
                    bounds.Size.X,bounds.Size.Y).HasPoint(new Vector2(offset.Dot(right),offset.Dot(up))))
                {
                    nearest = t;
                    best = actor.Npc;
                }
            }

            var center = GetActorCenter(actor.Npc);
            var delta = center - origin;
            float along = delta.Dot(ray);
            float radius = actor.Span * 2.5f;
            if (along < -radius || along - radius > nearest) continue;
            // Keep distant, sub-pixel targets usable without stealing direct hits.
            if (along > 0 && along < far && !camera.IsPositionBehind(center))
            {
                var screen = camera.UnprojectPosition(center);
                float height = screen.DistanceTo(camera.UnprojectPosition(center + up * actor.Span));
                float d = mouse.DistanceTo(screen);
                if (height < 24 && d < padding) { small = actor.Npc; padding = d; }
            }
            if ((delta - along * ray).LengthSquared() > radius * radius) continue;
            if (Touches(actor, origin, ray, ref nearest)) best = actor.Npc;
        }
        reach = best != null ? nearest : float.MaxValue;
        return best ?? small;
    }

    /// <summary>The corpse under the mouse, or one close beside it, when nothing closer than that is in the way.</summary>
    internal string? PickCorpse(Camera3D camera, Vector2 mouse, float before = float.MaxValue)
    {
        var (origin, ray, far) = Sight(camera, mouse);
        // Bodies sink a little into the ground.
        float nearest = Math.Min(before, far + .3f), padding = 14f;
        string? best = null, beside = null;
        foreach (var (id, body) in _corpses)
        {
            if (!body.Holder.IsVisibleInTree()) continue;
            var center = body.Holder.GlobalPosition + Vector3.Up * body.Span * .15f;
            var delta = center - origin;
            float along = delta.Dot(ray), radius = body.Span * 2.5f;
            if (along < -radius || along - radius > nearest) continue;
            if (before == float.MaxValue && along > 0 && along < far + 1f && !camera.IsPositionBehind(center)
                && mouse.DistanceTo(camera.UnprojectPosition(center)) is var off && off < padding) { beside = id; padding = off; }
            if ((delta - along * ray).LengthSquared() <= radius * radius && Touches(body, origin, ray, ref nearest)) best = id;
        }
        return best ?? beside;
    }

    /// <summary>The line from the camera through the mouse, and how far it goes before a wall or a door.</summary>
    private (Vector3 Origin, Vector3 Ray, float Far) Sight(Camera3D camera, Vector2 mouse)
    {
        Vector3 origin = camera.ProjectRayOrigin(mouse), ray = camera.ProjectRayNormal(mouse);
        float far = camera.Far / Math.Max(.001f, -ray.Dot(camera.GlobalBasis.Z));
        using var query = PhysicsRayQueryParameters3D.Create(origin, origin + ray * far, 1 | ZoneDoors.PickLayer);
        var wall = GetWorld3D().DirectSpaceState.IntersectRay(query);
        return (origin, ray, wall.Count != 0 ? origin.DistanceTo(wall["position"].AsVector3()) : far);
    }

    /// <summary>Whether the line meets the model as it is posed now, closer than nearest, which then becomes that distance.</summary>
    private static bool Touches(Actor actor, Vector3 origin, Vector3 ray, ref float nearest)
    {
        bool touched = false;
        foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(actor.Model))
        {
            if (!part.IsVisibleInTree() || part.Mesh == null) continue;
            var inverse = part.GlobalTransform.AffineInverse();
            var start = inverse * origin;
            var direction = inverse.Basis * ray;
            var shape = actor.Template.ShapeOf(part.Mesh);
            foreach (var surface in shape.Surfaces)
            {
                var points = shape.Posed(part, surface);
                var corners = surface.Corners;
                for (int i=0; i+2<corners.Length; i+=3)
                {
                    // Two-sided ray/triangle intersection. Keep t in world meters.
                    var a = points[corners[i]];
                    var edge = points[corners[i+1]] - a;
                    var side = points[corners[i+2]] - a;
                    var p = direction.Cross(side);
                    float det = edge.Dot(p);
                    if (Math.Abs(det) < 1e-9f) continue;
                    var from = start - a;
                    float u = from.Dot(p) / det;
                    if (u < 0 || u > 1) continue;
                    var q = from.Cross(edge);
                    float v = direction.Dot(q) / det;
                    if (v < 0 || u + v > 1) continue;
                    float t = side.Dot(q) / det;
                    if (t <= 0 || t >= nearest) continue;
                    nearest = t;
                    touched = true;
                }
            }
        }
        return touched;
    }
}
