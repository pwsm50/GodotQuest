using Godot;

namespace CampCheck.World;

/// <summary>
/// Murk, tint and a very slight wobble while the camera is below the surface. Slime hides what is a few metres off, and
/// lava even more. On the character select screen only the tint is left, so that a character who logged out down there can be seen.
/// </summary>
internal sealed partial class UnderwaterView : CanvasLayer
{
    private readonly ZoneRegions _water;
    private readonly Godot.Environment _environment;
    private readonly ShaderMaterial _shader = new();
    private readonly ColorRect _screen = new();
    private Color _clearColor;
    private float _clearDensity, _clearSky, _amount, _thinned;
    private List<ShaderMaterial>? _surfaces;

    internal bool Submerged { get; private set; }
    internal bool InLava { get; private set; }
    internal bool InSlime { get; private set; }

    internal UnderwaterView(ZoneRegions water, Godot.Environment environment)
    {
        Name = "UnderwaterView";
        // Over the 3D view, under every panel.
        Layer = -10;
        _water = water;
        _environment = environment;
    }

    public override void _Ready()
    {
        _shader.Shader = GD.Load<Shader>("res://Shaders/underwater.gdshader");
        _screen.Material = _shader;
        _screen.MouseFilter = Control.MouseFilterEnum.Ignore;
        _screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _screen.Visible = false;
        AddChild(_screen);
    }

    // The zone can leave the tree and come back, and its air must not stay murky.
    public override void _ExitTree()
    {
        if (Submerged) Clear();
        Submerged = InLava = InSlime = false;
        if (_thinned > 0f) ThinLava(0f);
    }

    public override void _Process(double delta)
    {
        if (GetViewport().GetCamera3D() is not { } camera) return;
        // 1 on the select screen, falling to 0 as the camera swings into the game.
        float portrait = camera is CharacterShot shot ? shot.Portrait : 0f;
        ThinLava(portrait > 0f && _water.IsLava(((CharacterShot)camera).Subject + Vector3.Up * .3f) ? portrait : 0f);

        bool wet = _water.Contains(camera.GlobalPosition);
        // The murk switches at once: a fade would show clear water for a moment.
        if (wet && !Submerged) (_clearColor, _clearDensity, _clearSky) = (_environment.FogLightColor, _environment.FogDensity, _environment.FogSkyAffect);
        else if (!wet && Submerged) Clear();
        Submerged = wet;
        InLava = wet && _water.IsLava(camera.GlobalPosition);
        InSlime = wet && _water.IsSlime(camera.GlobalPosition);
        if (wet)
        {
            var (color, density, tint) = InLava ? (new Color(.85f, .20f, .03f), .8f, new Color(1f, .80f, .64f))
                : InSlime ? (new Color(.13f, .24f, .05f), .3f, new Color(.62f, .92f, .45f))
                : (new Color(.09f, .34f, .40f), .026f, new Color(.62f, .88f, .95f));
            _environment.FogLightColor = color;
            _environment.FogDensity = Mathf.Lerp(density, MathF.Min(density, .02f), portrait);
            _environment.FogSkyAffect = 1f;
            _shader.SetShaderParameter("tint", tint);
        }
        _amount = InLava ? 1f : Mathf.MoveToward(_amount, wet ? 1f : 0f, (float)delta * 4f);
        _shader.SetShaderParameter("lava", InLava ? 1f - portrait : 0f);
        _screen.Visible = _amount > 0f;
        _shader.SetShaderParameter("amount", _amount);
    }

    private void Clear() => (_environment.FogLightColor, _environment.FogDensity, _environment.FogSkyAffect) = (_clearColor, _clearDensity, _clearSky);

    private void ThinLava(float amount)
    {
        if (amount == _thinned) return;
        _thinned = amount;
        _surfaces ??= LavaSurface.Of(GetParent());
        LavaSurface.Thin(_surfaces, 1f - .72f * amount);
    }
}
