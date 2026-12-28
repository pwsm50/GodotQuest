using Godot;

namespace CampCheck.World;

/// <summary>Makes one corpse easy to find: the body glows, also through walls, and a shaft of light stands on it.</summary>
internal partial class CorpseBeacon : Node3D
{
    internal const double Seconds = 60;
    private const float ShaftHeight = 14f, ShaftWidth = .9f;
    private readonly Func<string, Node3D?> _find;
    private readonly List<MeshInstance3D> _lit = [];
    private readonly MeshInstance3D _shaft;
    private Node3D? _body;
    private double _left;

    /// <summary>The corpse that is marked now.</summary>
    internal string? Id { get; private set; }
    internal bool Shining => _shaft.Visible && _lit.Any(p => IsInstanceValid(p) && p.MaterialOverlay == _glow);

    private readonly ShaderMaterial _glow = new()
    {
        RenderPriority = 90,
        Shader = new Shader { Code = """
            shader_type spatial;
            render_mode unshaded, blend_add, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;
            void fragment() {
                float rim = pow(1.0 - abs(dot(normalize(NORMAL), normalize(VIEW))), 1.5);
                float pulse = 0.75 + 0.25 * sin(TIME * 4.0);
                ALBEDO = vec3(1.0, 0.72, 0.25) * (0.10 + 0.75 * rim) * pulse;
            }
            """ }
    };

    internal CorpseBeacon(Func<string, Node3D?> find)
    {
        _find = find;
        AddChild(_shaft = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(ShaftWidth, ShaftHeight), CenterOffset = Vector3.Up * ShaftHeight / 2 },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, ExtraCullMargin = ShaftHeight, Visible = false,
            MaterialOverride = new ShaderMaterial { Shader = new Shader { Code = """
                shader_type spatial;
                render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
                void vertex() {
                    // Upright, turned to the camera, and never thinner than it can be seen from afar.
                    vec3 foot = MODEL_MATRIX[3].xyz;
                    vec3 to = CAMERA_POSITION_WORLD - foot;
                    vec3 side = normalize(vec3(to.z, 0.0, -to.x) + vec3(0.0001, 0.0, 0.0));
                    float wide = max(1.0, length(to) / 40.0);
                    vec3 at = foot + side * VERTEX.x * wide + vec3(0.0, VERTEX.y, 0.0);
                    POSITION = PROJECTION_MATRIX * VIEW_MATRIX * vec4(at, 1.0);
                }
                void fragment() {
                    float across = 1.0 - abs(UV.x - 0.5) * 2.0;
                    float core = across * across * across;
                    float up = 1.0 - UV.y;
                    ALBEDO = vec3(1.0, 0.74, 0.3) * core * (1.0 - up) * (0.6 + 0.12 * sin(TIME * 4.0));
                }
                """ } }
        });
    }

    /// <summary>Marks a corpse for a while. Null ends it.</summary>
    internal void Mark(string? id)
    {
        Fade();
        (Id, _left) = (id, Seconds);
        Follow();
    }

    public override void _Process(double delta)
    {
        if (Id == null) return;
        if ((_left -= delta) <= 0) Mark(null);
        else Follow();
    }

    /// <summary>The body can be made anew, as when it becomes free for all.</summary>
    private void Follow()
    {
        var body = Id == null ? null : _find(Id);
        if (body != _body)
        {
            Fade();
            _body = body;
            if (body != null)
                foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(body))
                    if (part.MaterialOverlay == null) { part.MaterialOverlay = _glow; _lit.Add(part); }
        }
        _shaft.Visible = body != null;
        if (body != null) _shaft.GlobalPosition = body.GlobalPosition;
    }

    private void Fade()
    {
        foreach (var part in _lit) if (IsInstanceValid(part) && part.MaterialOverlay == _glow) part.MaterialOverlay = null;
        _lit.Clear();
        _body = null;
        _shaft.Visible = false;
    }
}
