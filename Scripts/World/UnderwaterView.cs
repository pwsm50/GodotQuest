using Godot;

namespace CampCheck.World;

/// <summary>Murk, tint and a very slight wobble while the camera is below the surface. Slime hides what is a few metres off, lava nearly everything.</summary>
internal sealed partial class UnderwaterView : CanvasLayer
{
    private readonly ZoneRegions _water;
    private readonly Godot.Environment _environment;
    private readonly ShaderMaterial _shader = new();
    private readonly ColorRect _screen = new();
    private readonly Color _clearColor;
    private readonly float _clearDensity, _clearSky;
    private float _amount;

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
        _clearColor = environment.FogLightColor;
        _clearDensity = environment.FogDensity;
        _clearSky = environment.FogSkyAffect;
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

    public override void _Process(double delta)
    {
        if (GetViewport().GetCamera3D() is not { } camera) return;
        bool wet = _water.Contains(camera.GlobalPosition);
        bool lava = wet && _water.IsLava(camera.GlobalPosition), slime = wet && _water.IsSlime(camera.GlobalPosition);
        if (wet != Submerged || lava != InLava || slime != InSlime)
        {
            // The murk switches at once: a fade would show clear water for a moment.
            Submerged = wet;
            InLava = lava;
            InSlime = slime;
            if (wet) _shader.SetShaderParameter("tint", slime ? new Color(.62f, .92f, .45f) : new Color(.62f, .88f, .95f));
            _environment.FogLightColor = lava ? new Color(.85f, .20f, .03f) : slime ? new Color(.13f, .24f, .05f) : wet ? new Color(.09f, .34f, .40f) : _clearColor;
            _environment.FogDensity = lava ? 2.2f : slime ? .3f : wet ? .026f : _clearDensity;
            _environment.FogSkyAffect = wet ? 1f : _clearSky;
        }
        _amount = lava ? 1f : Mathf.MoveToward(_amount, wet ? 1f : 0f, (float)delta * 4f);
        _shader.SetShaderParameter("lava", lava ? 1f : 0f);
        _screen.Visible = _amount > 0f;
        _shader.SetShaderParameter("amount", _amount);
    }
}
