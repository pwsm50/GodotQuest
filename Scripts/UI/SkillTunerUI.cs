using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Tracking;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Debug window with buttons to raise and lower every skill the class can ever learn. It stays open during play.</summary>
internal sealed partial class SkillTunerUI : CanvasLayer
{
    internal const int WindowLayer = 24;
    private const int Wide = 1180, High = 1200;
    private readonly CharacterState _character;
    private readonly VBoxContainer _list;
    private readonly Label _badge;
    private readonly List<(string Id, Label Value, Label Note, Button Reset)> _rows = [];
    private int _level;
    internal event Action? Changed;

    internal SkillTunerUI(CharacterState character)
    {
        _character = character;
        Name = "SkillTuner";
        Layer = WindowLayer;
        var root = Root(this, "SkillTunerRoot");
        var win = Window(root, Wide, High, "SKILLS", "Debug", "star", Hide, out _badge, out _, "Your own values come back with Reset", "");
        Btn(win, "Reset all", Wide - 246, 182, 200, 54, () => { _character.ResetDebugSkills(); Tell(); }, size: 21);
        Txt(win, "Any value up to the highest the class ever reaches, whatever the level.", 54, 182, 860, 54, 22, Muted);
        Scroll(win, 38, 254, Wide - 76, High - 78 - 254 - 20, out _list, 8);
        Hide();
    }

    internal void Open()
    {
        Show();
        Fill();
    }

    /// <summary>Changes a skill, as the buttons do.</summary>
    internal void Nudge(string skill, int by)
    {
        int most = SkillDatabase.GetFinalCap(_character, skill);
        _character.SetDebugSkill(skill, Math.Clamp(_character.GetSkill(skill) + by, 0, most));
        Tell();
    }

    private void Fill()
    {
        Clear(_list);
        _rows.Clear();
        _level = _character.Level;
        // Tracking first: it is what these buttons were made for.
        foreach (var skill in SkillDatabase.All.Where(s => SkillDatabase.GetFinalCap(_character, s.Id) > 0).OrderBy(s => s.Id != SkillDatabase.Track).ThenBy(s => s.Name, StringComparer.OrdinalIgnoreCase))
        {
            string id = skill.Id;
            var row = new Panel { CustomMinimumSize = new Vector2(0, 66), MouseFilter = Control.MouseFilterEnum.Pass };
            row.AddThemeStyleboxOverride("panel", Style("ffffff07", "ffffff00", 12));
            _list.AddChild(row);
            Txt(row, skill.Name, 20, 0, 300, 66, 24);
            int x = 330;
            foreach (int by in new[] { -10, -1, 1, 10 })
            {
                if (by == 1) x += 96;
                Btn(row, by > 0 ? "+" + by : "−" + -by, x, 8, 74, 50, () => Nudge(id, by), size: 21);
                x += 82;
            }
            var value = Txt(row, "", 492, 0, 96, 66, 26, Gold, align: Folio.Center, bold: true);
            var note = Txt(row, "", 770, 0, 190, 66, 20, Muted);
            var reset = Btn(row, "Reset", 962, 8, 110, 50, () => { _character.ResetDebugSkills(id); Tell(); }, size: 20);
            _rows.Add((id, value, note, reset));
        }
        Update();
    }

    private void Tell()
    {
        Update();
        Changed?.Invoke();
    }

    private void Update()
    {
        _badge.Text = $"Level {_character.Level} {_character.ClassName}";
        foreach (var (id, value, note, reset) in _rows)
        {
            value.Text = _character.GetSkill(id).ToString();
            note.Text = id == SkillDatabase.Track ? $"reaches {TrackingRules.RangeMeters(_character):0} m"
                : $"cap {SkillDatabase.GetCap(_character.Class.ToString(), _character.Level, id)}";
            reset.Disabled = !_character.DebugSkills.ContainsKey(id);
        }
    }

    public override void _Process(double delta)
    {
        if (Visible && _level != _character.Level) Fill();
    }
}
