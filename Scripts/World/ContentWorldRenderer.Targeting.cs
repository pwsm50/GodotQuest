using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.UI;
using Godot;

namespace CampCheck.World;

public partial class ContentWorldRenderer
{
    private GameSettings? _markerSettings;
    private CharacterState? _characterState;
    private int _markerLevel, _markerTargetLevel;
    private bool _markerDirty = true;
    private readonly List<(MeshInstance3D Mesh, uint Layers)> _outlined = new();

    // Distance is in world meters, keeping line width independent of ring radius.
    private readonly ShaderMaterial _ringShader = new()
    {
        Shader = new Shader { Code = """
            shader_type spatial;
            render_mode unshaded, cull_disabled, depth_draw_never, shadows_disabled;
            uniform vec4 tint : source_color;
            uniform float radius;
            uniform float thickness;
            uniform float glow;
            void fragment() {
                float d = abs((length(UV - vec2(0.5)) * 3.0 - 1.0) * radius);
                float edge = max(fwidth(d), 0.001);
                float half_width = thickness * 0.5;
                float line = 1.0 - smoothstep(half_width - edge, half_width + edge, d);
                float halo = exp(-max(0.0, d - half_width) * 34.0) * glow;
                ALBEDO = tint.rgb * (1.0 + glow * line);
                ALPHA = max(line, halo);
            }
            """ }
    };

    // The second camera sees only the selected meshes. Reuse their animation, cutouts
    // and skinning, and dilate the transparent viewport's alpha outside the silhouette.
    // Its color holds the target's depth, so the line can hide behind anything closer.
    private const uint SelectionLayer = 1u << 19;
    // Outside the 20 layers an ordinary camera sees, so these quads reach only the mask.
    private const uint MaskQuadLayer = 1u << 24;
    private SubViewport? _mask;
    private Camera3D _maskCamera = null!;
    private MeshInstance3D _edgeQuad = null!;
    private ShaderMaterial _edge = null!;
    private float _outlineSpan;
    // Blended surfaces write no depth. Blacken their color first, so black means "depth unknown".
    private const string MaskClearCode = """
        shader_type spatial;
        render_mode unshaded, fog_disabled, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled, blend_mul;
        void vertex() { POSITION = vec4(VERTEX.xy, 1.0, 1.0); }
        void fragment() { ALBEDO = vec3(0.0); ALPHA = 1.0; }
        """;
    // The inverted test against a quad at the far plane keeps the antialiased coverage in alpha.
    private const string MaskDepthCode = """
        shader_type spatial;
        render_mode unshaded, fog_disabled, cull_disabled, depth_draw_never, depth_test_inverted, shadows_disabled;
        uniform sampler2D own_depth : hint_depth_texture, filter_nearest, repeat_disable;
        void vertex() { POSITION = vec4(VERTEX.xy, 0.000001, 1.0); }
        void fragment() {
            ivec2 at = ivec2(FRAGCOORD.xy);
            float z = texelFetch(own_depth, at, 0).r;
            if (z <= 0.000001) {
                // A partly covered pixel can resolve to the empty background.
                ivec2 last = textureSize(own_depth, 0) - 1;
                for (int y=-1; y<=1; y++) for (int x=-1; x<=1; x++)
                    z = max(z, texelFetch(own_depth, clamp(at + ivec2(x,y), ivec2(0), last), 0).r);
            }
            vec4 view = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, z, 1.0);
            ALBEDO = vec3(1.0 / (1.0 - view.z / view.w));
            ALPHA = 1.0;
        }
        """;
    private const string OutlineCode = """
        shader_type spatial;
        render_mode unshaded, fog_disabled, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled;
        uniform sampler2D silhouette : filter_linear, repeat_disable;
        uniform sampler2D scene_depth : hint_depth_texture, filter_nearest, repeat_disable;
        uniform vec4 tint : source_color;
        uniform vec2 center_uv;
        uniform vec2 extent;
        uniform float near_depth;
        uniform float width_px;
        uniform float glow;
        void vertex() {
            POSITION = vec4(VERTEX.xy, 1.0, 1.0);
        }
        // One over the distance along the view, which changes evenly across a flat surface.
        float nearness(vec2 uv, mat4 inv_projection) {
            vec4 view = inv_projection * vec4(uv * 2.0 - 1.0, textureLod(scene_depth, uv, 0.0).r, 1.0);
            return -view.w / view.z;
        }
        float gentler(float a, float b) { return abs(a) < abs(b) ? a : b; }
        // The silhouette at uv, or nothing where the surface under this pixel is closer to the camera.
        float seen(vec2 uv, float surface) {
            vec4 mask = texture(silhouette, uv);
            if (mask.a < 0.004) return 0.0;
            float code = mask.r / mask.a;
            float target = code > 0.0002 ? 1.0 / code - 1.0 : near_depth;
            return 1.0 / max(surface, 0.000001) < target * 0.996 - 0.02 ? 0.0 : mask.a;
        }
        void fragment() {
            vec2 uv = SCREEN_UV;
            if (any(greaterThan(abs(uv - center_uv), extent))) discard;
            float here = nearness(uv, INV_PROJECTION_MATRIX);
            // Follow the surface's own slope to each sample. Otherwise the ground just in front
            // of a foot, slightly closer than the foot, would erase the line under it.
            vec2 px = 1.0 / VIEWPORT_SIZE;
            vec2 slope = vec2(
                gentler(nearness(uv + vec2(px.x,0.0), INV_PROJECTION_MATRIX) - here, here - nearness(uv - vec2(px.x,0.0), INV_PROJECTION_MATRIX)),
                gentler(nearness(uv + vec2(0.0,px.y), INV_PROJECTION_MATRIX) - here, here - nearness(uv - vec2(0.0,px.y), INV_PROJECTION_MATRIX)));
            // On something thin, such as a sword, both neighbors are background. Limit the reach.
            float most = here * 0.04;
            float inside = texture(silhouette,uv).a;
            if (inside > 0.995) discard;
            vec2 step_uv = max(0.85, width_px) / VIEWPORT_SIZE;
            float line = 0.0;
            float halo = 0.0;
            for (int i=0; i<12; i++) {
                float angle = float(i) * 0.523598776;
                vec2 offset = vec2(cos(angle),sin(angle))*step_uv;
                float drift = dot(slope, offset * VIEWPORT_SIZE);
                line += seen(uv+offset, here + clamp(drift,-most,most));
                if (glow > 0.0) halo += seen(uv+offset*1.85, here + clamp(drift*1.85,-most,most));
            }
            float edge = smoothstep(0.0, 3.8, line);
            ALBEDO = tint.rgb;
            ALPHA = (1.0-inside) * min(width_px,1.0) * max(edge,glow*halo/10.0);
        }
        """;

    // The graphics card prepares a shader when it first draws, about 50 ms for these. They live as long as the game, so
    // that this happens once, and WarmOutline has it happen before play.
    private static readonly Shader MaskClear = new() { Code = MaskClearCode }, MaskDepth = new() { Code = MaskDepthCode },
        OutlineShader = new() { Code = OutlineCode };

    private void CreateMask()
    {
        (_mask, _maskCamera, _edgeQuad, _edge) = BuildMask(this);
        ProcessPriority = 100;
    }

    /// <summary>Draws an invisible outline around a model for a few frames, so that the first target does not hold the game up.</summary>
    internal static async Task WarmOutline(Node3D world, Node3D model, int frames)
    {
        var (mask, eye, quad, edge) = BuildMask(world);
        var parts = NearMobTemplate.FindAll<MeshInstance3D>(model).Select(part => (Part: part, part.Layers)).ToList();
        foreach (var (part, layers) in parts) part.Layers = layers | SelectionLayer;
        edge.SetShaderParameter("extent", -Vector2.One); // discards every pixel
        mask.Size = new(256, 256);
        mask.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
        quad.Visible = true;
        for (int i = 0; i < frames; i++)
        {
            if (world.GetViewport().GetCamera3D() is { } camera)
                (eye.GlobalTransform, eye.Fov, eye.Near, eye.Far) = (camera.GlobalTransform, camera.Fov, camera.Near, camera.Far);
            await world.ToSignal(world.GetTree(), SceneTree.SignalName.ProcessFrame);
            if (!IsInstanceValid(world) || !world.IsInsideTree()) return;
        }
        foreach (var (part, layers) in parts) if (IsInstanceValid(part)) part.Layers = layers;
        mask.QueueFree();
        quad.QueueFree();
    }

    private static (SubViewport, Camera3D, MeshInstance3D, ShaderMaterial) BuildMask(Node parent)
    {
        var mask = new SubViewport {
            // Without a place for shadows, or the lamps would draw theirs once more for it.
            TransparentBg = true, UseHdr2D = true, Msaa3D = Viewport.Msaa.Msaa2X, PositionalShadowAtlasSize = 0,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled,
            GuiDisableInput = true
        };
        parent.AddChild(mask);
        var camera = new Camera3D {
            CullMask = SelectionLayer | MaskQuadLayer, Current = true,
            Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.ClearColor }
        };
        mask.AddChild(camera);
        mask.AddChild(MaskQuad(MaskClear, 126));
        mask.AddChild(MaskQuad(MaskDepth, 127));
        var edge = new ShaderMaterial { Shader = OutlineShader, RenderPriority = 100 };
        edge.SetShaderParameter("silhouette", mask.GetTexture());
        var quad = new MeshInstance3D {
            Mesh = new QuadMesh { Size = Vector2.One * 2 }, MaterialOverride = edge,
            IgnoreOcclusionCulling = true, ExtraCullMargin = 16384,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Visible = false
        };
        parent.AddChild(quad);
        return (mask, camera, quad, edge);
    }

    private static MeshInstance3D MaskQuad(Shader shader, int priority) => new()
    {
        Mesh = new QuadMesh { Size = Vector2.One * 2 }, Layers = MaskQuadLayer,
        MaterialOverride = new ShaderMaterial { Shader = shader, RenderPriority = priority },
        IgnoreOcclusionCulling = true, ExtraCullMargin = 16384,
        CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
    };

    public override void _Process(double delta)
    {
        if (_outlined.Count == 0 || _mask == null || GetViewport().GetCamera3D() is not {} camera) return;
        var size = camera.GetViewport().GetVisibleRect().Size;
        if (size.X < 1 || size.Y < 1) return;
        var center = _playerTarget != null ? _playerTarget.GlobalPosition + Vector3.Up * (_outlineSpan * .5f)
            : GetActorCenter(_target!);
        float depth = (camera.GlobalPosition-center).Dot(camera.GlobalBasis.Z);
        bool visible = depth > camera.Near && depth < camera.Far;
        _edgeQuad.Visible = visible;
        _mask.RenderTargetUpdateMode = visible ? SubViewport.UpdateMode.Always : SubViewport.UpdateMode.Disabled;
        if (!visible) return;
        var resolution = (Vector2I)(size * Math.Min(1f,1080f/size.Y)).Round();
        if (_mask.Size != resolution) _mask.Size = resolution;
        _maskCamera.GlobalTransform = camera.GlobalTransform;
        _maskCamera.Fov = camera.Fov;
        _maskCamera.Near = camera.Near;
        _maskCamera.Far = camera.Far;
        var screen = camera.UnprojectPosition(center);
        float pixels = screen.DistanceTo(camera.UnprojectPosition(center + camera.GlobalBasis.Y * _outlineSpan));
        // Full width up to 10 m, then fall off with distance. Protect tiny models even nearby.
        float distance = camera.GlobalPosition.DistanceTo(center);
        float width = _markerSettings!.Outline.Thickness * Math.Min(1f,10f / Math.Max(.01f,distance));
        _edge.SetShaderParameter("width_px",Math.Min(width, pixels * .035f));
        _edge.SetShaderParameter("center_uv",screen / size);
        _edge.SetShaderParameter("extent",Vector2.One * (pixels * 2.5f + 26f) / size);
        _edge.SetShaderParameter("near_depth",Math.Max(camera.Near, depth - _outlineSpan * .7f));
    }

    internal void ConfigureMarker(GameSettings settings, CharacterState character)
    {
        _markerSettings = settings;
        _characterState = character;
        InvalidateMarker();
    }

    internal void InvalidateMarker() => _markerDirty = true;

    private void ClearOutline()
    {
        if (_outlined.Count == 0) return;
        foreach (var (mesh,layers) in _outlined)
            if (IsInstanceValid(mesh)) mesh.Layers = layers;
        _outlined.Clear();
        _edgeQuad.Hide();
        _mask!.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
    }

    internal static Color ColorOf(ConColor con) => new(con switch
    {
        ConColor.Red => "ff3939",
        ConColor.Yellow => "ffda38",
        ConColor.White => "ffffff",
        ConColor.Blue => "488cff",
        ConColor.LightBlue => "60dbff",
        _ => "47df70"
    });

    private void RefreshMarker(float height)
    {
        ClearOutline();
        _markerDirty = false;
        _markerLevel = _characterState?.Level ?? 0;
        _markerTargetLevel = _target?.Def.Level ?? 0;
        if (_target != null) TintLabel(_target);
        var settings = _markerSettings ??= new GameSettings(false);
        var style = settings.OutlineTargets ? settings.Outline : settings.Ring;
        Color color = style.MatchCon && _target != null
            ? ColorOf(Experience.Con(_markerLevel, _target.Def.Level)) : style.Tint;
        _targetRing.Visible = !settings.OutlineTargets;
        if (!settings.OutlineTargets)
        {
            float radius = Mathf.Clamp(height * .42f, .45f, 4f) * settings.RingSize / 100f;
            _targetRing.Scale = new Vector3(radius,1,radius);
            _ringShader.SetShaderParameter("radius",radius);
            _ringShader.SetShaderParameter("tint",color);
            _ringShader.SetShaderParameter("thickness",style.Thickness / 100f);
            _ringShader.SetShaderParameter("glow",style.Glow / 100f);
            return;
        }

        var model = _playerTarget?.ModelRoot;
        if (_target != null && _actors.TryGetValue(_target.Id,out var actor)) model = actor.Model;
        if (model == null) return;
        if (_mask == null) CreateMask();
        _outlineSpan = _target != null && _actors.TryGetValue(_target.Id,out var body) ? body.Span : height;
        _edge.SetShaderParameter("tint",color);
        _edge.SetShaderParameter("glow",style.Glow / 100f);
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(model))
        {
            _outlined.Add((mesh,mesh.Layers));
            mesh.Layers |= SelectionLayer;
        }
    }
}
