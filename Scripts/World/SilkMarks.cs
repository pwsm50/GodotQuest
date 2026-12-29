using Godot;

namespace CampCheck.World;

/// <summary>
/// What the gear of Terrorantula leaves in the world for everyone to see: web on the ground, cocoons, and the ripples that the Eight-Eyed
/// Visor shows its wearer. A few polygons and tiny textures, as EverQuest's own things have.
/// </summary>
internal sealed partial class SilkMarks : Node3D
{
    private const float RippleSeconds = 1.1f, RippleMeters = .9f, SightMeters = 80f;
    private const int MostRipples = 40;

    private sealed class Mark
    {
        internal required MeshInstance3D Body;
        internal required StandardMaterial3D Look;
        internal float Age, Seconds, Strength;
        internal bool Ripples;
    }

    private readonly List<Mark> _marks = new();
    private Texture2D? _web, _ring, _wrap;

    internal int Webs => _marks.Count(m => !m.Ripples);
    internal int Ripples => _marks.Count(m => m.Ripples);

    internal SilkMarks() => Name = "SilkMarks";

    public override void _Process(double delta)
    {
        for (int i = _marks.Count - 1; i >= 0; i--)
        {
            var mark = _marks[i];
            float share = (mark.Age += (float)delta) / mark.Seconds;
            if (share >= 1f) { mark.Body.QueueFree(); _marks.RemoveAt(i); continue; }
            if (mark.Ripples) mark.Body.Scale = Vector3.One * (.2f + share * .8f);
            // The rest fades in its last second.
            mark.Look.AlbedoColor = mark.Look.AlbedoColor with { A = mark.Strength * (mark.Ripples ? 1f - share : Math.Min(1f, mark.Seconds - mark.Age)) };
        }
    }

    internal void Web(Vector3 at, float seconds)
    {
        if (Far(at)) return;
        Lay(new PlaneMesh { Size = new Vector2(1.9f, 1.9f) }, _web ??= Draw(32, WebDot), at + Vector3.Up * .05f, seconds, .8f, false).RotateY(Random.Shared.NextSingle() * Mathf.Tau);
    }

    internal void Cocoon(Vector3 at, float height, float seconds)
    {
        if (Far(at)) return;
        var shell = new SphereMesh { Radius = height * .3f, Height = height * 1.12f, RadialSegments = 8, Rings = 5 };
        Lay(shell, _wrap ??= Draw(32, (x, y) => .72f + .28f * (((x + y * 2) / 3 + y / 5) % 3) / 2f), at + Vector3.Up * height * .54f, seconds, .93f, false);
    }

    /// <summary>Seen through walls.</summary>
    internal void Ripple(Vector3 at)
    {
        if (Ripples >= MostRipples) return;
        Lay(new PlaneMesh { Size = Vector2.One * RippleMeters * 2f }, _ring ??= Draw(32, (x, y) => MathF.Abs(new Vector2(x - 15.5f, y - 15.5f).Length() - 13f) < 1.6f ? 1f : 0f), at + Vector3.Up * .06f, RippleSeconds, .75f, true);
    }

    private bool Far(Vector3 at) => GetViewport()?.GetCamera3D() is { } camera && camera.GlobalPosition.DistanceTo(at) > SightMeters;

    private MeshInstance3D Lay(PrimitiveMesh mesh, Texture2D picture, Vector3 at, float seconds, float strength, bool ripples)
    {
        var look = new StandardMaterial3D
        {
            AlbedoTexture = picture, AlbedoColor = new Color(ripples ? new Color(.75f, .9f, 1f) : new Color(.93f, .92f, .86f), strength), Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            TextureFilter = BaseMaterial3D.TextureFilterEnum.Nearest, ShadingMode = ripples ? BaseMaterial3D.ShadingModeEnum.Unshaded : BaseMaterial3D.ShadingModeEnum.PerPixel,
            SpecularMode = BaseMaterial3D.SpecularModeEnum.Disabled, NoDepthTest = ripples, CullMode = BaseMaterial3D.CullModeEnum.Disabled, RenderPriority = ripples ? 5 : 1,
        };
        mesh.Material = look;
        var body = new MeshInstance3D { Mesh = mesh, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(body);
        body.GlobalPosition = at;
        _marks.Add(new Mark { Body = body, Look = look, Seconds = seconds, Strength = strength, Ripples = ripples });
        return body;
    }

    /// <summary>Eight threads outward and rings that sag between them.</summary>
    private static float WebDot(int x, int y)
    {
        var from = new Vector2(x - 15.5f, y - 15.5f);
        float away = from.Length(), turn = Mathf.PosMod(from.Angle(), Mathf.Pi / 4f), off = Math.Min(turn, Mathf.Pi / 4f - turn);
        if (away > 15.5f) return 0f;
        if (off * away < .6f) return 1f;
        float sagged = away * (1f + off * .35f);
        return sagged % 4.6f < 1f ? .85f : 0f;
    }

    private static Texture2D Draw(int size, Func<int, int, float> dot)
    {
        var image = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) image.SetPixel(x, y, new Color(1f, 1f, 1f, dot(x, y)));
        return ImageTexture.CreateFromImage(image);
    }
}
