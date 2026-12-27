using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

public partial class ContentWorldRenderer
{
    // Mouse hits depend only on the rendered camera. Tab keeps its own range and facing rules.
    internal SpawnedNpc? PickVisible(Camera3D camera, Vector2 mouse)
    {
        Vector3 origin = camera.ProjectRayOrigin(mouse);
        Vector3 ray = camera.ProjectRayNormal(mouse);
        float far = camera.Far / Math.Max(.001f, -ray.Dot(camera.GlobalBasis.Z));
        using var query = PhysicsRayQueryParameters3D.Create(origin, origin + ray * far, 1 | ZoneDoors.PickLayer);
        var wall = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (wall.Count != 0) far = origin.DistanceTo(wall["position"].AsVector3());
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
                        best = actor.Npc;
                    }
                }
            }
        }
        return best ?? small;
    }
}
