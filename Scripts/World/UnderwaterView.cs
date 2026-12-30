using Godot;

namespace CampCheck.World;

/// <summary>
/// Murk, tint and a very slight wobble while the camera is below the surface. Slime hides what is a few metres off, and
/// lava even more. On the character select screen only the tint is left, so that a character who logged out down there can be seen.
/// </summary>
internal sealed partial class UnderwaterView : CanvasLayer
{
    /// <summary>How clear lava is, in metres: at this distance a third of the picture is left. The one value to change for more or less.</summary>
    internal const float LavaSight = 18f;

    /// <summary>The same for sludge.</summary>
    internal const float SludgeSight = 30f;
    /// <summary>How long filth runs off the view after coming up out of sludge.</summary>
    private const float DripSeconds = 2.2f;

    private readonly ZoneRegions _water;
    private readonly ZoneSky _sky;
    private readonly Func<Sea?> _sea;
    private readonly ShaderMaterial _shader = new();
    private readonly ColorRect _screen = new();
    private float _amount, _thinned, _portrait, _drip;
    private List<ShaderMaterial>? _surfaces, _sludge;
    private SludgeSurface.Filth _filth;

    internal bool Submerged { get; private set; }
    internal bool InLava { get; private set; }
    internal bool InSlime { get; private set; }
    internal bool InSludge { get; private set; }
    /// <summary>In the orb of Cazic-Thule, where EverQuest has slime but the water is clear.</summary>
    internal bool InOrb { get; private set; }
    private CrystalOrbNode? _orb;
    private bool _orbSought;

    internal UnderwaterView(ZoneRegions water, ZoneSky sky, string zone, Func<Sea?> sea)
    {
        _sea = sea;
        Name = "UnderwaterView";
        // Over the 3D view, under every panel.
        Layer = -10;
        _water = water;
        _sky = sky;
        _filth = SludgeSurface.Of(zone);
    }

    public override void _Ready()
    {
        _shader.Shader = GD.Load<Shader>("res://Shaders/underwater.gdshader");
        if (_water.HasSludge)
        {
            _shader.SetShaderParameter("clouds", LavaSurface.Clouds);
            // A canvas works with screen colours.
            _shader.SetShaderParameter("muck_dark", Screen(_filth.Bile * 1.3f));
            _shader.SetShaderParameter("muck_light", Screen(_filth.Scum * .8f));
        }
        _screen.Material = _shader;
        _screen.MouseFilter = Control.MouseFilterEnum.Ignore;
        _screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _screen.Visible = false;
        AddChild(_screen);
    }

    // The zone can leave the tree and come back, and its air must not stay murky.
    public override void _ExitTree()
    {
        if (Submerged) _sky.Surface();
        Submerged = InLava = InSlime = InSludge = InOrb = false;
        _drip = 0f;
        if (_thinned > 0f) ThinLava(0f);
    }

    public override void _Process(double delta)
    {
        if (GetViewport().GetCamera3D() is not { } camera) return;
        // 1 on the select screen, falling to 0 as the camera swings into the game.
        float portrait = camera is CharacterShot shot ? shot.Portrait : 0f;
        var subject = portrait > 0f ? ((CharacterShot)camera).Subject + Vector3.Up * .3f : default;
        ThinLava(portrait > 0f && (_water.IsLava(subject) || _water.IsSludge(subject)) ? portrait : 0f);

        var eye = _sea()?.Calm(camera.GlobalPosition) ?? camera.GlobalPosition;
        bool wet = _water.Contains(eye), sludge = wet && _water.IsSludge(eye), lava = wet && !sludge && _water.IsLava(eye), slime = wet && _water.IsSlime(eye), orb = slime && InsideOrb(eye);
        slime &= !orb;
        if (wet != Submerged || lava != InLava || slime != InSlime || orb != InOrb || sludge != InSludge || wet && portrait != _portrait)
        {
            // The murk switches at once: a fade would show clear water for a moment.
            _drip = InSludge && !wet && portrait == 0f ? 1f : 0f;
            Submerged = wet;
            InSludge = sludge;
            InLava = lava;
            InSlime = slime;
            InOrb = orb;
            _portrait = portrait;
            if (wet) _shader.SetShaderParameter("tint", sludge ? new Color(.90f, .88f, .60f) : lava ? new Color(1f, .80f, .64f) : slime ? new Color(.62f, .92f, .45f) : orb ? new Color(.74f, 1f, .84f) : new Color(.62f, .88f, .95f));
            // Lava glows by itself. The rest gets darker with the hour, but one still sees a few strokes ahead.
            var light = Colors.White.Lerp(_sky.Look.Light, .75f);
            float Thick(float density, float clear = .02f) => Mathf.Lerp(density, MathF.Min(density, clear), portrait);
            if (sludge) _sky.Dive(Fog(_filth) * light, Thick(1f / SludgeSight, .012f));
            else if (lava) _sky.Dive(new Color(.85f, .20f, .03f).Lerp(new Color(.50f, .17f, .06f), portrait), Thick(1f / LavaSight, .009f));
            else if (slime) _sky.Dive(new Color(.13f, .24f, .05f) * light, Thick(.3f));
            else if (orb) _sky.Dive(new Color(.07f, .27f, .15f), Thick(.012f));
            else if (wet) _sky.Dive(new Color(.09f, .34f, .40f) * light, Thick(.026f));
            else _sky.Surface();
        }
        _amount = InLava ? 1f : Mathf.MoveToward(_amount, wet ? 1f : 0f, (float)delta * 4f);
        _shader.SetShaderParameter("lava", InLava ? 1f - portrait : 0f);
        _shader.SetShaderParameter("muck", InSludge ? 1f - portrait : 0f);
        if (_drip > 0f) _drip = MathF.Max(0f, _drip - (float)delta / DripSeconds);
        _shader.SetShaderParameter("drip", _drip);
        _screen.Visible = _amount > 0f || _drip > 0f;
        _shader.SetShaderParameter("amount", _amount);
    }

    private bool InsideOrb(Vector3 eye)
    {
        if (!_orbSought) (_orb, _orbSought) = (GetParent().GetNodeOrNull<CrystalOrbNode>("Zone/CrystalOrb"), true);
        return IsInstanceValid(_orb) && _orb!.Holds(eye);
    }

    private static Vector3 Screen(Vector3 light)
    {
        var c = new Color(light.X, light.Y, light.Z).LinearToSrgb();
        return new Vector3(c.R, c.G, c.B);
    }

    /// <summary>The colour everything fades into: scum stirred into the liquid.</summary>
    private static Color Fog(SludgeSurface.Filth filth)
    {
        Vector3 c = Screen(filth.Bile.Lerp(filth.Scum, .22f));
        return new Color(c.X, c.Y, c.Z);
    }

    private void ThinLava(float amount)
    {
        if (amount == _thinned) return;
        _thinned = amount;
        _surfaces ??= LavaSurface.Of(GetParent());
        LavaSurface.Thin(_surfaces, 1f - .72f * amount);
        _sludge ??= SludgeSurface.In(GetParent());
        foreach (var material in _sludge) material.SetShaderParameter("veil", 1f - .8f * amount);
    }
}
