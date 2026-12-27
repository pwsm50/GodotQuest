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

    private readonly ZoneRegions _water;
    private readonly ZoneSky _sky;
    private readonly ShaderMaterial _shader = new();
    private readonly ColorRect _screen = new();
    private float _amount, _thinned, _portrait;
    private List<ShaderMaterial>? _surfaces;

    internal bool Submerged { get; private set; }
    internal bool InLava { get; private set; }
    internal bool InSlime { get; private set; }

    internal UnderwaterView(ZoneRegions water, ZoneSky sky)
    {
        Name = "UnderwaterView";
        // Over the 3D view, under every panel.
        Layer = -10;
        _water = water;
        _sky = sky;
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
        if (Submerged) _sky.Surface();
        Submerged = InLava = InSlime = false;
        if (_thinned > 0f) ThinLava(0f);
    }

    public override void _Process(double delta)
    {
        if (GetViewport().GetCamera3D() is not { } camera) return;
        // 1 on the select screen, falling to 0 as the camera swings into the game.
        float portrait = camera is CharacterShot shot ? shot.Portrait : 0f;
        ThinLava(portrait > 0f && _water.IsLava(((CharacterShot)camera).Subject + Vector3.Up * .3f) ? portrait : 0f);

        bool wet = _water.Contains(camera.GlobalPosition), lava = wet && _water.IsLava(camera.GlobalPosition), slime = wet && _water.IsSlime(camera.GlobalPosition);
        if (wet != Submerged || lava != InLava || slime != InSlime || wet && portrait != _portrait)
        {
            // The murk switches at once: a fade would show clear water for a moment.
            Submerged = wet;
            InLava = lava;
            InSlime = slime;
            _portrait = portrait;
            if (wet) _shader.SetShaderParameter("tint", lava ? new Color(1f, .80f, .64f) : slime ? new Color(.62f, .92f, .45f) : new Color(.62f, .88f, .95f));
            // Lava glows by itself. The rest gets darker with the hour, but one still sees a few strokes ahead.
            var light = Colors.White.Lerp(_sky.Look.Light, .75f);
            float Thick(float density, float clear = .02f) => Mathf.Lerp(density, MathF.Min(density, clear), portrait);
            if (lava) _sky.Dive(new Color(.85f, .20f, .03f).Lerp(new Color(.50f, .17f, .06f), portrait), Thick(1f / LavaSight, .009f));
            else if (slime) _sky.Dive(new Color(.13f, .24f, .05f) * light, Thick(.3f));
            else if (wet) _sky.Dive(new Color(.09f, .34f, .40f) * light, Thick(.026f));
            else _sky.Surface();
        }
        _amount = InLava ? 1f : Mathf.MoveToward(_amount, wet ? 1f : 0f, (float)delta * 4f);
        _shader.SetShaderParameter("lava", InLava ? 1f - portrait : 0f);
        _screen.Visible = _amount > 0f;
        _shader.SetShaderParameter("amount", _amount);
    }

    private void ThinLava(float amount)
    {
        if (amount == _thinned) return;
        _thinned = amount;
        _surfaces ??= LavaSurface.Of(GetParent());
        LavaSurface.Thin(_surfaces, 1f - .72f * amount);
    }
}
