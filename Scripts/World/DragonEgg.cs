using Godot;

namespace CampCheck.World;

/// <summary>
/// The egg of prismatic light in the gate of the Arena. Its colors come from the angle at which light meets it, so they change as the
/// player walks around it. While the dragons are here or it rests, it is dark. docs/reference/dragon-flight.md.
/// </summary>
internal sealed partial class DragonEgg : StaticBody3D
{
    internal const float Height = 2f;
    private const float Wide = .74f, Floats = .18f, NameMeters = 16f, SeenMeters = 250f;

    private readonly Node3D _body = new() { Name = "Body" };
    private readonly ShaderMaterial _shell, _aura, _pool;
    private readonly OmniLight3D _light;
    private readonly GpuParticles3D _sparks, _motes;
    private readonly Label3D _label;
    private float _life = 1f, _now;

    /// <summary>It can be woken.</summary>
    internal bool Awake { get; set; } = true;
    internal float Life => _life;

    private const string Rainbow = """
        vec3 rainbow(float t) { return 0.5 + 0.5 * cos(6.28318 * (t + vec3(0.0, 0.33, 0.67))); }
        float hash(vec3 p) { p = fract(p * vec3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return fract((p.x + p.y) * p.z); }
        float noise(vec3 p) {
            vec3 i = floor(p), f = fract(p);
            f = f * f * (3.0 - 2.0 * f);
            return mix(mix(mix(hash(i), hash(i + vec3(1,0,0)), f.x), mix(hash(i + vec3(0,1,0)), hash(i + vec3(1,1,0)), f.x), f.y),
                       mix(mix(hash(i + vec3(0,0,1)), hash(i + vec3(1,0,1)), f.x), mix(hash(i + vec3(0,1,1)), hash(i + vec3(1,1,1)), f.x), f.y), f.z);
        }
        """;

    internal DragonEgg()
    {
        Name = "DragonEgg";
        (CollisionLayer, CollisionMask) = (1, 0);
        AddChild(new CollisionShape3D { Shape = new CapsuleShape3D { Radius = Wide, Height = Height + Floats }, Position = Vector3.Up * (Height + Floats) / 2f });
        AddChild(_body);
        const GeometryInstance3D.ShadowCastingSetting off = GeometryInstance3D.ShadowCastingSetting.Off;
        _shell = new ShaderMaterial { Shader = new Shader { Code = "shader_type spatial;\nrender_mode specular_schlick_ggx;\nuniform float life = 1.0;\nvarying vec3 at;\n" + Rainbow + """
            void vertex() { at = VERTEX; }
            void fragment() {
                vec3 n = normalize(NORMAL), v = normalize(VIEW);
                // Cut like a gem: the surface breaks into small crystal faces, each with a slant of its own.
                vec3 q = at * 3.4, base = floor(q), cell = base;
                float first = 9.0, second = 9.0;
                for (int i = 0; i < 27; i++) {
                    vec3 c = base + vec3(float(i % 3), float((i / 3) % 3), float(i / 9)) - 1.0;
                    vec3 to = c + vec3(hash(c), hash(c + 7.0), hash(c + 13.0)) - q;
                    float d = dot(to, to);
                    if (d < first) { second = first; first = d; cell = c; } else if (d < second) { second = d; }
                }
                float edge = 1.0 - smoothstep(0.0, 0.07, sqrt(second) - sqrt(first));
                vec3 slant = vec3(hash(cell + 3.0), hash(cell + 5.0), hash(cell + 11.0)) - 0.5;
                vec3 face = normalize(n + slant * 0.5);
                float facing = clamp(dot(face, v), 0.0, 1.0);
                float rim = pow(1.0 - clamp(dot(n, v), 0.0, 1.0), 2.5);
                // Clouds of light that drift deep inside.
                vec3 deep = at - (inverse(MODEL_MATRIX) * INV_VIEW_MATRIX * vec4(v, 0.0)).xyz * 0.35;
                float swirl = noise(deep * 3.0 + vec3(0.0, -TIME * 0.35, TIME * 0.12)) * 0.65 + noise(deep * 7.0 + vec3(TIME * 0.3, -TIME * 0.5, 0.0)) * 0.35;
                vec3 color = mix(vec3(0.75), rainbow(facing * 0.9 + at.y * 0.3 + swirl * 0.6 + hash(cell) * 0.12 + TIME * 0.045), 0.8);
                float glint = pow(clamp(dot(face, normalize(v + vec3(0.25, 0.4, 0.1))), 0.0, 1.0), 60.0) * step(0.45, hash(cell + floor(TIME * 1.5 + hash(cell) * 5.0)));
                float awake = life;
                ALBEDO = mix(vec3(0.13, 0.14, 0.19) * (0.75 + 0.5 * hash(cell)), color * 0.5, awake);
                NORMAL = face;
                METALLIC = 0.35;
                ROUGHNESS = mix(0.4, 0.07, awake);
                EMISSION = awake * (color * (0.12 + 0.75 * swirl * swirl) + mix(color, vec3(1.0), 0.45) * (rim * 0.9 + edge * 0.3) + vec3(2.5) * glint)
                    + (1.0 - awake) * color * (0.05 * rim + 0.03 * edge);
            }
            """ } };
        _body.AddChild(new MeshInstance3D { Name = "Shell", Mesh = Lathe(1f), MaterialOverride = _shell, VisibilityRangeEnd = SeenMeters });
        _aura = new ShaderMaterial { RenderPriority = 3, Shader = new Shader { Code = "shader_type spatial;\nrender_mode unshaded, blend_add, depth_draw_never, shadows_disabled;\nuniform float life = 1.0;\nvarying vec3 at;\n" + Rainbow + """
            void vertex() { at = VERTEX; }
            void fragment() {
                // Brightest near the egg and gone at the edge of this larger shell, torn by rising wisps.
                float facing = clamp(dot(normalize(NORMAL), normalize(VIEW)), 0.0, 1.0);
                float angle = atan(at.z, at.x);
                float wisps = noise(vec3(cos(angle) * 2.2, at.y * 1.6 - TIME * 0.7, sin(angle) * 2.2)) * noise(vec3(cos(angle) * 5.0, at.y * 3.0 - TIME * 1.3, sin(angle) * 5.0 + 4.0));
                float glow = pow(facing, 2.0);
                ALBEDO = rainbow(at.y * 0.3 - TIME * 0.06 + wisps * 0.8) * glow * (0.10 + 2.2 * wisps) * life;
            }
            """ } };
        _body.AddChild(new MeshInstance3D { Name = "Aura", Mesh = Lathe(1.9f), MaterialOverride = _aura, CastShadow = off, VisibilityRangeEnd = SeenMeters });
        _pool = new ShaderMaterial { RenderPriority = 2, Shader = new Shader { Code = "shader_type spatial;\nrender_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled;\nuniform float life = 1.0;\n" + Rainbow + """
            void fragment() {
                // What the egg throws on the ground: turning rays, split into colors.
                vec2 p = UV * 2.0 - 1.0;
                float r = length(p), a = atan(p.y, p.x);
                float rays = pow(0.5 + 0.5 * sin(a * 7.0 + TIME * 0.25 + 2.0 * noise(vec3(p * 3.0, TIME * 0.2))), 3.0) * 0.6 + pow(0.5 + 0.5 * sin(a * 11.0 - TIME * 0.17), 5.0) * 0.4;
                float fade = pow(clamp(1.0 - r, 0.0, 1.0), 1.6) * smoothstep(0.12, 0.3, r);
                ALBEDO = rainbow(r * 1.3 - TIME * 0.05) * fade * (0.12 + 0.75 * rays) * life;
            }
            """ } };
        AddChild(new MeshInstance3D { Name = "Pool", Mesh = new QuadMesh { Size = Vector2.One * 7.5f, Orientation = PlaneMesh.OrientationEnum.Y }, Position = Vector3.Up * .04f, MaterialOverride = _pool, CastShadow = off, VisibilityRangeEnd = SeenMeters });
        AddChild(_sparks = Particles(70, 2.6f, .16f, new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere, EmissionSphereRadius = 1f, Direction = Vector3.Up, Spread = 60f, Gravity = new Vector3(0f, .12f, 0f),
            InitialVelocityMin = .05f, InitialVelocityMax = .35f, ScaleMin = .3f, ScaleMax = 1.2f,
        }));
        AddChild(_motes = Particles(26, 5f, .1f, new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Ring, EmissionRingAxis = Vector3.Up, EmissionRingRadius = 1.7f, EmissionRingInnerRadius = 1.2f, EmissionRingHeight = 1.6f,
            Direction = Vector3.Up, Spread = 20f, Gravity = Vector3.Zero, InitialVelocityMin = .1f, InitialVelocityMax = .3f, OrbitVelocityMin = .06f, OrbitVelocityMax = .12f,
            ScaleMin = .6f, ScaleMax = 1.4f,
        }));
        AddChild(_light = new OmniLight3D { Position = Vector3.Up * 1.4f, OmniRange = 11f, OmniAttenuation = 1.2f, LightSpecular = .4f, ShadowEnabled = false, DistanceFadeEnabled = true, DistanceFadeBegin = 70f, DistanceFadeLength = 25f });
        AddChild(_label = new Label3D
        {
            Name = "NameLabel", Text = "Prismatic Egg", FontSize = 96, PixelSize = .0026f, OutlineSize = 10, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Position = Vector3.Up * (Height + Floats + .5f), VisibilityRangeEnd = NameMeters, Modulate = new Color(.88f, .93f, 1f),
        });
    }

    private static GpuParticles3D Particles(int amount, float life, float size, ParticleProcessMaterial way)
    {
        way.ColorRamp = new GradientTexture1D { Gradient = new Gradient { Offsets = [0f, .2f, .6f, 1f], Colors = [new Color(1, 1, 1, 0), Colors.White, new Color(1, 1, 1, .8f), new Color(1, 1, 1, 0)] } };
        return new GpuParticles3D
        {
            Amount = amount, Lifetime = life, Preprocess = life, Randomness = .5f, ProcessMaterial = way, Position = Vector3.Up * 1.1f,
            VisibilityAabb = new Aabb(Vector3.One * -4f, Vector3.One * 8f), VisibilityRangeEnd = 90f, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            DrawPass1 = new QuadMesh
            {
                Size = Vector2.One * size,
                Material = new ShaderMaterial { RenderPriority = 4, Shader = new Shader { Code = """
                    shader_type spatial;
                    render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled;
                    varying float twinkle;
                    varying vec3 tint;
                    void vertex() {
                        float size = length(MODEL_MATRIX[0].xyz);
                        twinkle = 0.55 + 0.45 * sin(TIME * 7.0 + float(INSTANCE_ID) * 2.4);
                        float t = fract(float(INSTANCE_ID) * 0.618);
                        tint = mix(vec3(1.0), 0.5 + 0.5 * cos(6.28318 * (t + vec3(0.0, 0.33, 0.67))), 0.7);
                        MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0] * size, INV_VIEW_MATRIX[1] * size, INV_VIEW_MATRIX[2] * size, MODEL_MATRIX[3]);
                    }
                    void fragment() {
                        // A star with four points and a soft middle.
                        vec2 p = abs(UV * 2.0 - 1.0);
                        float star = max(0.0, 1.0 - (sqrt(p.x) + sqrt(p.y))) * 2.2 + pow(max(0.0, 1.0 - length(p)), 4.0) * 0.7;
                        ALBEDO = mix(tint, vec3(1.0), clamp(star - 0.6, 0.0, 1.0)) * star * COLOR.a * twinkle * 1.6;
                    }
                    """ } },
            },
        };
    }

    /// <summary>An egg, standing on its blunt end.</summary>
    private static ArrayMesh Lathe(float grown)
    {
        const int around = 48, up = 32;
        var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        float add = (grown - 1f) * .55f;
        for (int j = 0; j <= up; j++)
        {
            float turn = MathF.PI * j / up, u = -MathF.Cos(turn), high = Height / 2f + add, wide = Wide + add;
            float r = wide * MathF.Sin(turn) * (1f - .2f * u), y = high * u;
            // At a right angle to the way the side goes on from here.
            var slope = new Vector2(high * MathF.Sin(turn), -wide * (MathF.Cos(turn) * (1f - .2f * u) - .2f * MathF.Sin(turn) * MathF.Sin(turn))).Normalized();
            for (int i = 0; i <= around; i++)
            {
                float a = MathF.Tau * i / around;
                tool.SetNormal(new Vector3(MathF.Cos(a) * slope.X, slope.Y, MathF.Sin(a) * slope.X));
                tool.AddVertex(new Vector3(MathF.Cos(a) * r, y, MathF.Sin(a) * r));
            }
        }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < around; i++)
            {
                int a = j * (around + 1) + i, b = a + around + 1;
                foreach (int k in new[] { a, a + 1, b, a + 1, b + 1, b }) tool.AddIndex(k);
            }
        return tool.Commit();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _now += dt;
        float wanted = Awake ? 1f : 0f;
        if (_life != wanted)
        {
            _life = Mathf.MoveToward(_life, wanted, dt / 1.5f);
            foreach (var part in new[] { _shell, _aura, _pool }) part.SetShaderParameter("life", _life);
        }
        if (_sparks.Emitting != Awake) _sparks.Emitting = _motes.Emitting = Awake;
        // Dark, it settles on the ground.
        _body.Position = Vector3.Up * (Height / 2f + (Floats * .6f + .06f * MathF.Sin(_now * 1.3f)) * _life);
        _body.Rotation = new Vector3(0f, _now * .35f, 0f);
        _light.LightColor = Color.FromHsv(Mathf.PosMod(_now * .06f, 1f), .45f, 1f);
        _light.LightEnergy = _life * (1.5f + .25f * MathF.Sin(_now * 2.1f));
        _light.Visible = _life > .01f;
    }
}
