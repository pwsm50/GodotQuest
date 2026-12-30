using CampCheck.Game.Characters;
using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Takes the light of the sky away where a roof keeps it out. <see cref="Daylight"/> says where that is, and
/// daylight_sheet.gdshader draws it. Lamps and fires keep their light. docs/reference/daylight.md
/// </summary>
internal sealed partial class ZoneSky
{
    private const int Lamps = 16;
    /// <summary>By day enough is left to find the way. At night the sky gives little more than that anyway.</summary>
    private const float Left = .15f, LeftAtNight = .7f;

    private MeshInstance3D? _inside;
    private readonly float[] _lamps = new float[Lamps * 2 * 4];
    private readonly List<(float Away, OmniLight3D Light)> _near = new();
    private Image? _lampImage;
    private ImageTexture? _lampPicture;
    private static ImageTexture? _lampsShown;
    internal static readonly bool AlwaysTellForTest = OS.GetEnvironment("CAMP_CHECK_LAMPS") == "always";

    internal bool InsideForTest => _inside is { Visible: true };
    internal Vector3 InsideLightForTest { get; private set; }
    /// <summary>For the checks and pictures of how it was before.</summary>
    internal static bool InsideOffForTest = OS.GetEnvironment("CAMP_CHECK_DAYLIGHT") == "off";

    private void Inside()
    {
        if (Mood.Indoors || _day == null || DisplayServer.GetName() == "headless") return;
        if (_inside == null)
        {
            AddChild(_inside = Everywhere(new MeshInstance3D
            {
                // Before all else that is see-through, the dark crowns and gusts too.
                Name = "Inside", SortingOffset = -1e6f, SortingUseAabbCenter = false,
                Mesh = new QuadMesh { Size = Vector2.One, Material = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/daylight_sheet.gdshader"), RenderPriority = (int)Material.RenderPriorityMin } },
            }));
            _lampPicture = ImageTexture.CreateFromImage(_lampImage = Image.CreateEmpty(2, Lamps, false, Image.Format.Rgbaf));
        }
        _inside.Visible = !_aside && !InsideOffForTest;
        if (_aside) return;
        static Vector3 Plain(Color color) { var c = color.SrgbToLinear(); return new(c.R, c.G, c.B); }
        var above = Plain(Look.Top) * .6f + Plain(Look.Horizon) * .25f + Plain(Look.Ground) * .15f;
        var sky = (Plain(Look.Ambient) * (1f - Look.AmbientSky) + above * Look.AmbientSky) * Look.AmbientEnergy;
        float bright = Mathf.Max(1e-4f, sky.X * .3f + sky.Y * .59f + sky.Z * .11f);
        // Eyes that see in the dark see in the dark of a tunnel too, by day as well.
        float sight = Eyes switch { NightSight.Ultravision => 2.1f, NightSight.Infravision => 1.5f, _ => 1f };
        // Rock and wood take the blue out of what little light gets in.
        var left = new Vector3(bright, bright, bright).Lerp(sky, .35f) * Mathf.Min(LeftAtNight, Left * sight * Mathf.Lerp(1f, Brightly, .5f) / bright);
        InsideLightForTest = left / bright;
        var fog = _murk == null ? Look.Fog.SrgbToLinear() * _env.FogLightEnergy : default;
        RenderingServer.GlobalShaderParameterSet("day_sky", sky);
        RenderingServer.GlobalShaderParameterSet("day_inside", left);
        RenderingServer.GlobalShaderParameterSet("day_sun", new Vector4(-Look.Shine.X, -Look.Shine.Y, -Look.Shine.Z, _sun.ShadowEnabled ? _sun.DirectionalShadowMaxDistance : 0f));
        RenderingServer.GlobalShaderParameterSet("day_sun_color", _sun.Visible ? Plain(Look.ShineColor) * Look.ShineEnergy : Vector3.Zero);
        RenderingServer.GlobalShaderParameterSet("day_fog", new Vector4(fog.R, fog.G, fog.B, _murk == null ? _env.FogDensity : 0f));
        Lights();
    }

    /// <summary>The lamps nearest to the camera, for the shader, which has to know what they add.</summary>
    private void Lights()
    {
        _near.Clear();
        if (GetViewport()?.GetCamera3D() is not { } camera) return;
        var eye = camera.GlobalPosition;
        foreach (var light in FireLights.Shining.Concat(LightShadows.Borne))
        {
            if (!IsInstanceValid(light) || light.LightEnergy <= .01f || !light.IsVisibleInTree() || light.GetWorld3D() != GetWorld3D()) continue;
            _near.Add((light.GlobalPosition.DistanceTo(eye) - light.OmniRange, light));
        }
        _near.Sort((a, b) => a.Away.CompareTo(b.Away));
        int count = Math.Min(Lamps, _near.Count);
        for (int i = 0; i < count; i++)
        {
            var light = _near[i].Light;
            var (at, color) = (light.GlobalPosition, light.LightColor.SrgbToLinear() * light.LightEnergy);
            float[] one = [at.X, at.Y, at.Z, light.OmniRange, color.R, color.G, color.B, light.OmniAttenuation];
            one.CopyTo(_lamps, i * 8);
        }
        if (count > 0)
        {
            _lampImage!.SetData(2, Lamps, false, Image.Format.Rgbaf, System.Runtime.InteropServices.MemoryMarshal.AsBytes(_lamps.AsSpan()));
            _lampPicture!.Update(_lampImage);
        }
        // Only when it is another one. Godot looks again at every piece in the zone whose shader reads it, seen or not, which is all water.
        if (_lampsShown != _lampPicture || AlwaysTellForTest) RenderingServer.GlobalShaderParameterSet("day_lamps", _lampsShown = _lampPicture!);
        RenderingServer.GlobalShaderParameterSet("day_lamp_count", (float)count);
    }
}
