using Godot;

namespace CampCheck.World;

/// <summary>
/// Thick mist around a spot, drawn over everything further away. It hides that a set ends there, and it can spread out until
/// nothing is left of it.
/// </summary>
internal sealed partial class Mist : MeshInstance3D
{
    private const float Begins = 9f;

    /// <summary>From here on nothing can be seen.</summary>
    private readonly float _closed;

    private static Shader? _shader;
    private readonly ShaderMaterial _look = new();
    private float _open = -1f, _seconds;

    internal Mist(Vector3 middle, float light, float closed)
    {
        _closed = closed;
        Name = "Mist";
        _look.Shader = _shader ??= new Shader { Code = Code };
        _look.RenderPriority = (int)Material.RenderPriorityMax;
        _look.SetShaderParameter("middle", middle + Vector3.Up);
        _look.SetShaderParameter("low", new Color("222a33").Lerp(new Color("5f7080"), light));
        _look.SetShaderParameter("high", new Color("36424e").Lerp(new Color("b4c2ce"), light));
        Mesh = new QuadMesh { Size = new Vector2(2f, 2f), Material = _look };
        CustomAabb = new Aabb(Vector3.One * -1e5f, Vector3.One * 2e5f);
        CastShadow = ShadowCastingSetting.Off;
        Reach(0f);
    }

    /// <summary>Takes the colors of a place whose sky is not the one on screen, see <see cref="ZoneSky.Aside"/>.</summary>
    internal void Match(SkyLook sky)
    {
        _look.SetShaderParameter("low", sky.Fog.Darkened(.25f));
        _look.SetShaderParameter("high", sky.Horizon);
        _look.SetShaderParameter("shared", 0f);
    }

    /// <summary>Lets the mist spread out until it is gone.</summary>
    internal void Open(float seconds)
    {
        if (_open >= 0f) return;
        (_open, _seconds) = (0f, seconds);
    }

    public override void _Process(double delta)
    {
        if (_open < 0f) return;
        // A slow frame must not make it jump.
        _open += (float)Math.Min(delta, 1.0 / 30.0) / _seconds;
        if (_open >= 1f) QueueFree();
        else Reach(_open);
    }

    private void Reach(float open)
    {
        float t = Mathf.SmoothStep(0f, 1f, open), wide = MathF.Pow(30f, t);
        _look.SetShaderParameter("begins", Begins * wide);
        _look.SetShaderParameter("closed", _closed * wide);
        _look.SetShaderParameter("amount", 1f - Mathf.SmoothStep(.45f, 1f, open));
    }

    private const string Code = """
        shader_type spatial;
        render_mode unshaded, fog_disabled, cull_disabled, depth_test_disabled, depth_draw_never, shadows_disabled;
        uniform sampler2D depth : hint_depth_texture, repeat_disable, filter_nearest;
        global uniform vec3 zone_light;
        uniform vec3 middle;
        uniform vec4 low : source_color;
        uniform vec4 high : source_color;
        uniform float begins = 14.0;
        uniform float closed = 60.0;
        uniform float amount = 1.0;
        uniform float shared = 0.8;

        float hash(vec3 p) { p = fract(p * .3183099 + .1); p *= 17.0; return fract(p.x * p.y * p.z * (p.x + p.y + p.z)); }
        float noise(vec3 x) {
            vec3 i = floor(x), f = fract(x);
            f = f * f * (3.0 - 2.0 * f);
            return mix(mix(mix(hash(i), hash(i + vec3(1, 0, 0)), f.x), mix(hash(i + vec3(0, 1, 0)), hash(i + vec3(1, 1, 0)), f.x), f.y),
                mix(mix(hash(i + vec3(0, 0, 1)), hash(i + vec3(1, 0, 1)), f.x), mix(hash(i + vec3(0, 1, 1)), hash(i + vec3(1, 1, 1)), f.x), f.y), f.z);
        }

        void vertex() { POSITION = vec4(VERTEX.xy, 1.0, 1.0); }

        void fragment() {
            float d = max(textureLod(depth, SCREEN_UV, 0.0).r, 1e-6);
            vec4 v = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, d, 1.0);
            vec3 at = (INV_VIEW_MATRIX * vec4(v.xyz / v.w, 1.0)).xyz;
            vec3 eye = INV_VIEW_MATRIX[3].xyz, way = normalize(at - eye);
            float far = distance(at, middle);
            // Slow swells, looked up where the mist closes for what lies behind it.
            vec3 p = eye + way * min(distance(at, eye), closed * .7);
            vec3 drift = vec3(TIME * .35, TIME * .05, TIME * .22);
            float swell = noise(p * .07 + drift * .3) * .65 + noise(p * .19 - drift * .5) * .35;
            float thick = smoothstep(begins, closed, far * (.82 + swell * .42));
            // Lower ground lies deeper in it.
            thick = max(thick, smoothstep(closed * .85, closed, far));
            ALBEDO = mix(low.rgb, high.rgb, clamp(way.y * 1.2 + .4 + (swell - .5) * 1.5, 0.0, 1.0)) * mix(vec3(1.0), zone_light, shared);
            ALPHA = clamp(thick * amount, 0.0, 1.0);
        }
        """;
}
