using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Words that come over the whole screen for some seconds, for something great that is about to happen in the world. They stand in the upper part,
/// take no clicks and never cover the middle. The later the omen, the further the frost creeps in from the edges. docs/reference/sleepers-tomb.md.
/// </summary>
internal sealed partial class OmenOverlay : Control
{
    internal const double ComeSeconds = 3, HoldSeconds = 8, GoSeconds = 3;
    private const int Wide = 1640, High = 240, FontHigh = 60;
    /// <summary>Where the middle of the words is, as a part of the height of the screen.</summary>
    private const float BandAt = .24f;

    private readonly Queue<(string Text, float Dire)> _waiting = new();
    private readonly ShaderMaterial _back, _front;
    private readonly ColorRect _veil;
    private readonly Label _words;
    private AudioStreamPlayer? _sound;
    private double _age = -1;

    internal string TextForTest => _age >= 0 ? _words.Text : "";
    internal void JumpForTest(double age) => _age = age;
    internal int WaitingForTest => _waiting.Count;
    internal static double Lasts => ComeSeconds + HoldSeconds + GoSeconds;

    internal OmenOverlay()
    {
        Name = "OmenOverlay";
        MouseFilter = MouseFilterEnum.Ignore;
        _back = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/omen.gdshader") };
        _back.SetShaderParameter("band_at", BandAt);
        _veil = new ColorRect { Material = _back, MouseFilter = MouseFilterEnum.Ignore };
        AddChild(_veil);
        _front = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/omen_words.gdshader") };
        _front.SetShaderParameter("wide", (float)Wide);
        _words = Folio.Txt(this, "", 0, 0, Wide, High, FontHigh, "ffffff", serif: true, HorizontalAlignment.Center, space: 3, wrap: true);
        _words.ClipText = false;
        _words.Material = _front;
        _words.AddThemeColorOverride("font_outline_color", new Color("000000c0"));
        _words.AddThemeConstantOverride("outline_size", 10);
        Hide();
    }

    /// <param name="dire">0 for the first of a row of omens, 1 for the last.</param>
    internal void Tell(string text, float dire)
    {
        _waiting.Enqueue((text, dire));
        if (_age < 0) Next();
    }

    private void Next()
    {
        if (!_waiting.TryDequeue(out var omen)) { _age = -1; Hide(); return; }
        _age = 0;
        _words.Text = omen.Text;
        _back.SetShaderParameter("dire", omen.Dire);
        _front.SetShaderParameter("dire", omen.Dire);
        Draw(0, 0);
        Show();
        Rumble(omen.Dire);
    }

    public override void _Process(double delta)
    {
        if (_age < 0) return;
        _age += delta;
        if (_age >= Lasts) { Next(); return; }
        Draw((float)Math.Min(1, _age / ComeSeconds), (float)Math.Clamp((_age - ComeSeconds - HoldSeconds) / GoSeconds, 0, 1));
    }

    private void Draw(float come, float go)
    {
        var all = GetParentOrNull<Control>()?.Size ?? GetViewportRect().Size;
        Size = _veil.Size = all;
        float wide = Math.Min(Wide, all.X - 40);
        _words.Size = new(wide, High);
        _words.Position = new((all.X - wide) / 2, all.Y * BandAt - High / 2f);
        _front.SetShaderParameter("wide", wide);
        _front.SetShaderParameter("shown", come);
        _front.SetShaderParameter("gone", go);
        _back.SetShaderParameter("screen", all);
        _back.SetShaderParameter("shown", Mathf.SmoothStep(0, 1, come) * (1 - Mathf.SmoothStep(0, 1, go)));
    }

    /// <summary>Far thunder, slowed down until it comes out of the ground.</summary>
    private void Rumble(float dire)
    {
        if (DisplayServer.GetName() == "headless" || !IsInsideTree() || (ClassicSounds.Shared?.Get("thunder2") ?? ClassicSounds.Shared?.Get("thunder1")) is not { } thunder) return;
        if (_sound == null) AddChild(_sound = new AudioStreamPlayer { Bus = GameSettings.EnvironmentBus });
        (_sound.Stream, _sound.PitchScale, _sound.VolumeDb) = (thunder, Mathf.Lerp(.55f, .38f, dire), Mathf.Lerp(-12f, -3f, dire));
        _sound.Play();
    }
}
