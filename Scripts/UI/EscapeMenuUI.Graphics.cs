using CampCheck.World;
using Godot;

namespace CampCheck.UI;

// The ready mixes of graphics settings, and a control for each effect.
public partial class EscapeMenuUI
{
    private readonly Dictionary<string, Button> _presets = new();
    private Label _presetNote = null!, _smoothingNote = null!, _sunShadowsNote = null!;
    private OptionButton _smoothing = null!, _sunShadows = null!;
    private HSlider _bloom = null!, _sunRays = null!, _storms = null!, _flashes = null!;
    private OptionButton _stormDetail = null!;
    private Label _stormDetailNote = null!;
    private readonly List<(CheckButton Box, Func<WorldEffects, bool> Read)> _effects = new();

    internal IReadOnlyDictionary<string, Button> PresetsForTest => _presets;
    internal HSlider BloomForTest => _bloom;
    internal string PresetNoteForTest => _presetNote.Text;

    // In the order of EdgeSmoothing.
    private static readonly (string Name, string Note)[] SmoothingNotes =
    [
        ("Off", "Edges show their steps."),
        ("Fast", "Blurs the steps a little (FXAA)."),
        ("Fine", "Finds the edges and keeps the rest sharp (SMAA)."),
        ("Finest", "Draws every edge four times as well (4x MSAA with SMAA). Costs the most in dense forests."),
    ];

    // In the order of StormDetail.
    private static readonly (string Name, string Note)[] StormNotes =
    [
        ("Low", "Even air, with as many drops as in heavy rain."),
        ("Medium", "Gusts of snow and dust move through the air."),
        ("High", "Finer gusts, and the most snow, rain and dust."),
    ];

    // In the order of SunShadows.
    private static readonly (string Name, string Note)[] ShadowNotes =
    [
        ("Off", "The sun and the moon throw no shadows."),
        ("Near", "Up to 110 m away."),
        ("Far", "Up to 200 m away, and finer close by."),
        ("Finest", "Up to 320 m away, with the most detail and soft edges."),
    ];

    private void AddPresetRow(VBoxContainer tab)
    {
        var row = Row();
        row.AddChild(RowName("Preset"));
        foreach (var preset in GraphicsPreset.All)
        {
            var button = MakeButton(preset.Name, () => Choose(preset), 20, minHeight: 46, paddingH: 18);
            button.CustomMinimumSize = new Vector2(120, 46);
            _presets[preset.Name] = button;
            row.AddChild(button);
        }
        row.AddChild(_presetNote = RowNote());
        tab.AddChild(row);
    }

    private void Choose(GraphicsPreset preset)
    {
        preset.ApplyTo(_settings);
        SyncControlsFromSettings();
        CommitSettings();
    }

    private void AddEffectRows(VBoxContainer tab)
    {
        _bloom = AddSliderRow(tab, "Bloom", "Fires, the sun and glints on water glow beyond their edges.",
            0, 100, 5, Percent, v => Change(e => e with { Bloom = (int)Math.Round(v) }), out _);
        _sunRays = AddSliderRow(tab, "Sun Rays", "Rays past trees, hills and houses when you look toward the sun, and faint ones from the moon.",
            0, 100, 5, Percent, v => Change(e => e with { SunRays = (int)Math.Round(v) }), out _);
        Effect("Contact Shading", "Corners and the ground below things are a little darker.", e => e.ContactShading, (e, on) => e with { ContactShading = on });
        Effect("Bounced Light", "Lit surfaces lend some of their color to those beside them.", e => e.BouncedLight, (e, on) => e with { BouncedLight = on });
        Effect("Light in the Air", "Fires and lamps glow in the air around them, and sunlight falls in shafts between trees.", e => e.LitAir, (e, on) => e with { LitAir = on });
        Effect("Water Reflections", "Water mirrors the shore and whoever stands there, not only the sky.", e => e.WaterReflections, (e, on) => e with { WaterReflections = on });
        Effect("Waves", "Lakes and seas rise and fall, more in rain and most in a storm.", e => e.Waves, (e, on) => e with { Waves = on });
        Effect("Rich Colors", "Slightly stronger colors and contrast.", e => e.RichColors, (e, on) => e with { RichColors = on });

        Effect("Swaying Trees", "Trees and plants move in the wind, more in rain and storms.", e => !e.StillTrees, (e, on) => e with { StillTrees = !on });

        _storms = AddSliderRow(tab, "Storms", "How thick the air is in blizzards, dust storms and thunderstorms.",
            0, 100, 5, Percent, v => Change(e => e with { StormsLess = 100 - (int)Math.Round(v) }), out _);
        _flashes = AddSliderRow(tab, "Lightning Flashes", "How much lightning lights up the land. When off, the bolts show faintly and nothing flashes.",
            0, 100, 5, Percent, v => Change(e => e with { FlashesLess = 100 - (int)Math.Round(v) }), out _);
        _stormDetail = AddChoiceRow(tab, "Storm Detail", StormNotes, index => _settings.Effects = _settings.Effects with { StormDetail = (StormDetail)index }, out _stormDetailNote);

        static string Percent(double v) => v < 1 ? "Off" : $"{v:0}%";
        void Change(Func<WorldEffects, WorldEffects> change)
        {
            _settings.Effects = change(_settings.Effects);
            CommitSettings();
        }
        void Effect(string name, string note, Func<WorldEffects, bool> read, Func<WorldEffects, bool, WorldEffects> write)
        {
            var box = MakeCheckButton(name, note);
            box.Toggled += on => { if (!_syncing) Change(e => write(e, on)); };
            _effects.Add((box, read));
            tab.AddChild(box);
        }
    }

    private void SyncGraphics()
    {
        var effects = _settings.Effects;
        (_bloom.Value, _sunRays.Value) = (effects.Bloom, effects.SunRays);
        (_storms.Value, _flashes.Value) = (100 - effects.StormsLess, 100 - effects.FlashesLess);
        Pick(_stormDetail, _stormDetailNote, StormNotes, (int)effects.StormDetail);
        foreach (var (box, read) in _effects) box.ButtonPressed = read(effects);
        Pick(_textures, _texturesNote, TextureNotes, (int)_settings.TextureLook);
        Pick(_smoothing, _smoothingNote, SmoothingNotes, (int)_settings.EdgeSmoothing);
        Pick(_sunShadows, _sunShadowsNote, ShadowNotes, (int)_settings.SunShadows);
        ShowPreset();
    }

    private void ShowPreset()
    {
        var now = GraphicsPreset.Of(_settings);
        foreach (var (name, button) in _presets) StyleTab(button, name == now?.Name);
        _presetNote.Text = now?.Note ?? "Your own mix.";
    }

    private static void Pick(OptionButton list, Label note, (string Name, string Note)[] choices, int index)
    {
        list.Select(index);
        note.Text = choices[index].Note;
    }

    private static HBoxContainer Row()
    {
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 14);
        return row;
    }

    private static Label RowName(string text)
    {
        var name = UiKit.Label(text, 21, UiKit.Text, false);
        name.CustomMinimumSize = new Vector2(250, 0);
        return name;
    }

    private static Label RowNote()
    {
        var note = UiKit.Label("", 17, UiKit.Muted, false);
        note.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        note.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        return note;
    }

    /// <summary>A list to pick from, with a line beside it about what is picked.</summary>
    private OptionButton AddChoiceRow(VBoxContainer tab, string name, (string Name, string Note)[] choices, Action<int> choose, out Label note)
    {
        var row = Row();
        row.AddChild(RowName(name));
        var list = new Dropdown { CustomMinimumSize = new Vector2(260, 46) };
        foreach (var choice in choices) list.AddItem(choice.Name);
        row.AddChild(list);
        var about = note = RowNote();
        row.AddChild(about);
        tab.AddChild(row);
        list.ItemSelected += index =>
        {
            if (_syncing) return;
            choose((int)index);
            about.Text = choices[(int)index].Note;
            CommitSettings();
        };
        return list;
    }
}
