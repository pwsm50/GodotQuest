using Godot;

namespace CampCheck.World;

/// <summary>
/// The ring around the target. It is drawn on the zone's own triangles around the target's feet, so it bends with every slope,
/// step and wall. On a lift or a ship, in deep water and high in the air it is a level ring at the feet.
/// docs/reference/target-ring.md.
/// </summary>
internal sealed partial class TargetRing : MeshInstance3D
{
    /// <summary>How far the target may move before the ground around it is collected again.</summary>
    private const float Spare = 1.5f;
    /// <summary>Feet this close to the ground stand on it.</summary>
    private const float Stands = .6f;
    /// <summary>Some visible ground lies higher than the solid one, and whoever stands there sinks in this far at most.</summary>
    private const float Sinks = 1.2f;
    /// <summary>How far down the ground is looked for below somebody in the air.</summary>
    private const float Below = 5f;
    private const float Lift = .07f;

    // The distance to the center is measured straight through the air, in meters. On a slope that gives a circle on the slope
    // itself, and against a wall an arc on the wall. The width of the line is measured along the surface.
    private static readonly Shader Look = new() { Code = """
        shader_type spatial;
        render_mode unshaded, cull_disabled, depth_draw_never, shadows_disabled;
        uniform vec4 tint : source_color;
        uniform vec3 center;
        uniform float radius;
        uniform float thickness;
        uniform float glow;
        varying vec3 at;
        varying flat vec3 up;
        void vertex() {
            at = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
            up = NORMAL;
            // Closer to the eye along the line of sight, so that it lies over the ground and yet exactly on it.
            vec4 view = VIEW_MATRIX * vec4(at, 1.0);
            float away = length(view.xyz);
            view.xyz *= 1.0 - min(0.5, (0.025 + away * 0.0015) / max(away, 0.001));
            POSITION = PROJECTION_MATRIX * view;
        }
        void fragment() {
            vec3 from_center = at - center;
            float away = length(from_center);
            vec3 normal = normalize(up);
            // The far side of a wall and the floor above belong to other places. Slopes and mounds may turn their backs, and
            // below the feet the ring runs down over any edge.
            float turned = dot(normal, from_center);
            if (from_center.y > 0.0 && turned > 0.05 + 0.6 * radius * smoothstep(0.0, 0.3, normal.y)) discard;
            float lean = dot(from_center / max(away, 0.001), normal);
            float along = max(sqrt(max(0.0, 1.0 - lean * lean)), 0.25);
            float d = abs(away - radius) / along;
            float edge = max(fwidth(away) / along, 0.001);
            float half_width = thickness * 0.5;
            float line = 1.0 - smoothstep(half_width - edge, half_width + edge, d);
            float halo = exp(-max(0.0, d - half_width) * 34.0) * glow;
            ALBEDO = tint.rgb * (1.0 + glow * line);
            ALPHA = max(line, halo);
        }
        """ };

    private readonly ShaderMaterial _look = new() { Shader = Look };
    private readonly ArrayMesh _ground = new();
    private readonly PlaneMesh _level = new() { Size = Vector2.One };
    private readonly List<Vector3> _corners = new();
    private Vector3 _middle;
    private float _radius = 1f, _reach = -1f;
    private ZoneWalls? _from;

    /// <summary>The zone's visible surfaces. They change when the rest of a zone arrives.</summary>
    internal Func<ZoneWalls?>? Surfaces { get; init; }
    internal Func<ZoneRegions?>? Water { get; init; }

    /// <summary>For the checks.</summary>
    internal bool OnGround { get; private set; }
    internal Vector3 Center { get; private set; }
    internal int Gathered { get; private set; }
    internal double SlowestMs { get; private set; }
    internal double TotalMs { get; private set; }
    internal int MostTriangles { get; private set; }
    /// <summary>Set by the checks: how long each step of an update took, and how often the runtime cleaned up its memory meanwhile.</summary>
    internal List<(double Search, double Prepare, double Upload, int Cleanups)>? Times { get; set; }
    internal IReadOnlyList<Vector3> Corners => _corners;

    internal TargetRing()
    {
        Name = "TargetRing";
        MaterialOverride = _look;
        CastShadow = ShadowCastingSetting.Off;
        TopLevel = true;
        Visible = false;
    }

    /// <summary>Two rings that nobody can see, one on the ground and one level, so that the graphics driver and the code are ready before the first target.</summary>
    internal static TargetRing[] Warm(Node3D world, Vector3 feet, ZoneWalls? walls)
    {
        TargetRing[] rings = [new() { Surfaces = () => walls }, new()];
        foreach (var ring in rings)
        {
            world.AddChild(ring);
            ring.Visible = true;
            // A line of less than no width.
            ring.Style(.5f, Colors.White, -1f, 0f);
            ring.Follow(feet);
        }
        return rings;
    }

    internal void Style(float radius, Color tint, float thickness, float glow)
    {
        _radius = radius;
        _look.SetShaderParameter("radius", radius);
        _look.SetShaderParameter("tint", tint);
        _look.SetShaderParameter("thickness", thickness);
        _look.SetShaderParameter("glow", glow);
        _level.Size = Vector2.One * (radius * 2f + 1f);
    }

    /// <param name="feet">Where the target stands, in the world.</param>
    internal void Follow(Vector3 feet)
    {
        if (!Visible || !IsInsideTree()) return;
        var (solid, carried) = SolidUnder(feet);
        float ground = carried ? float.NaN : GroundUnder(feet);
        // On a floor that is no part of the visible opaque surfaces, such as a grate, or afloat.
        if (feet.Y - ground > Stands && (feet.Y - solid < Stands || Water?.Invoke()?.Contains(feet + Vector3.Up * .1f) == true)) ground = float.NaN;
        OnGround = float.IsFinite(ground);
        Center = OnGround ? new(feet.X, ground, feet.Z) : feet + Vector3.Up * Lift;
        _look.SetShaderParameter("center", Center);
        Mesh wanted = OnGround ? _ground : _level;
        if (Mesh != wanted) Mesh = wanted;
        GlobalTransform = new Transform3D(Basis.Identity, OnGround ? Vector3.Zero : Center);
    }

    /// <summary>The height of what is solid below the feet, NaN when there is nothing, and whether it is a door, a lift or a ship. These move and are no part of the zone.</summary>
    private (float Height, bool Moves) SolidUnder(Vector3 feet)
    {
        using var query = PhysicsRayQueryParameters3D.Create(feet + Vector3.Up * .5f, feet + Vector3.Down * Below, 1 | ZoneDoors.SolidLayer | Ferries.HullLayer);
        if (GetWorld3D().DirectSpaceState.IntersectRay(query) is not { Count: > 0 } hit) return (float.NaN, false);
        return (((Vector3)hit["position"]).Y, hit["collider"].AsGodotObject() is CollisionObject3D body && (body.CollisionLayer & 1) == 0);
    }

    /// <summary>The height of the visible ground at the feet, the topmost if they sink into it, or else the closest below them. NaN when there is none.</summary>
    private float GroundUnder(Vector3 feet)
    {
        Gather(feet);
        float best = float.NaN;
        for (int i = 0; i < _corners.Count; i += 3)
        {
            Vector3 a = _corners[i], b = _corners[i + 1], c = _corners[i + 2];
            float all = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z);
            if (MathF.Abs(all) < 1e-7f || (b - a).Cross(c - a).Y <= 0f) continue;
            float u = ((b.Z - c.Z) * (feet.X - c.X) + (c.X - b.X) * (feet.Z - c.Z)) / all;
            float v = ((c.Z - a.Z) * (feet.X - c.X) + (a.X - c.X) * (feet.Z - c.Z)) / all;
            if (u < -.001f || v < -.001f || u + v > 1.001f) continue;
            float y = u * a.Y + v * b.Y + (1f - u - v) * c.Y;
            if (y > feet.Y + Sinks || y < feet.Y - Below) continue;
            if (float.IsNaN(best) || y > best) best = y;
        }
        return best;
    }

    private void Gather(Vector3 feet)
    {
        var from = Surfaces?.Invoke();
        // The glow ends well within half a meter of the line.
        float reach = _radius + .5f;
        if (from == _from && reach == _reach && feet.DistanceSquaredTo(_middle) < Spare * Spare) return;
        ulong start = Time.GetTicksUsec(), found, prepared;
        int cleanups = GC.CollectionCount(0);
        (_from, _reach, _middle) = (from, reach, feet);
        _corners.Clear();
        float half = reach + Spare;
        from?.Near(new Aabb(feet - new Vector3(half, half + Below, half), new Vector3(half * 2f, half * 2f + Below, half * 2f)), _corners);
        found = prepared = Time.GetTicksUsec();
        _ground.ClearSurfaces();
        if (_corners.Count > 0)
        {
            var points = _corners.ToArray();
            var normals = new Vector3[points.Length];
            for (int i = 0; i < points.Length; i += 3)
                normals[i] = normals[i + 1] = normals[i + 2] = (points[i + 1] - points[i]).Cross(points[i + 2] - points[i]).Normalized();
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Godot.Mesh.ArrayType.Max);
            arrays[(int)Godot.Mesh.ArrayType.Vertex] = points;
            arrays[(int)Godot.Mesh.ArrayType.Normal] = normals;
            prepared = Time.GetTicksUsec();
            _ground.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles, arrays);
        }
        Gathered++;
        ulong end = Time.GetTicksUsec();
        double ms = (end - start) / 1000.0;
        Times?.Add(((found - start) / 1000.0, (prepared - found) / 1000.0, (end - prepared) / 1000.0, GC.CollectionCount(0) - cleanups));
        (SlowestMs, TotalMs, MostTriangles) = (Math.Max(SlowestMs, ms), TotalMs + ms, Math.Max(MostTriangles, _corners.Count / 3));
    }
}
