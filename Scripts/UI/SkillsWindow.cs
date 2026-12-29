using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Every skill and language of the character. At a guild master each row also has a button for a lesson.</summary>
internal sealed partial class SkillsWindow : CanvasLayer, ILook
{
    private const int Wide = 1180, High = 1200, RowHigh = 58;
    private static readonly (string Title, SkillCategory[] Holds)[] Groups =
        [("Weapons", [SkillCategory.Weapon]), ("Fighting", [SkillCategory.Defense]), ("Magic", [SkillCategory.Magic]), ("Music", [SkillCategory.Instrument]),
            ("Other skills", [SkillCategory.Utility]), ("Crafts", [SkillCategory.Tradeskill])];

    private sealed record Line(Func<string> Value, Func<string?> WhyNot, Func<int> Price, Label Shown, Button Train);
    private readonly CharacterState _who;
    private readonly Func<int> _purse;
    private readonly Label _badge, _sub, _note;
    private readonly VBoxContainer _list;
    private readonly ScrollContainer _scroll;
    private readonly Button _skills, _languages;
    private readonly List<Line> _lines = [];
    private bool _showsLanguages;
    private readonly KeptChoices _kept;
    private double? _markup;
    private string _state = "", _rows = "";

    internal event Action<string>? SkillAsked;
    internal event Action<int>? LanguageAsked;
    internal event Action? Closed;
    /// <summary>The rows with their buttons, by name.</summary>
    internal Dictionary<string, Button> TrainForTest { get; } = [];

    internal SkillsWindow(CharacterState who, Func<int> purse)
    {
        (_who, _purse) = (who, purse);
        Name = "SkillsWindow";
        Layer = 24;
        var root = Root(this, "SkillsWindow");
        var win = Window(root, Wide, High, "SKILLS", "", "star", Close, out _badge, out _sub);
        _skills = Btn(win, "Skills", 48, 180, 200, 54, () => Turn(false), size: 22);
        _languages = Btn(win, "Languages", 258, 180, 200, 54, () => Turn(true), size: 22);
        _note = Txt(win, "", 480, 180, Wide - 530, 54, 21, Muted, align: Right);
        _scroll = Scroll(win, 38, 254, Wide - 76, High - 78 - 254 - 20, out _list, 6);
        Hide();
        _kept = new KeptChoices("skills", () => { if (Visible) Display(); }).Flag("languages", () => _showsLanguages, v => _showsLanguages = v);
        _kept.Read();
    }

    public void ReadLook() => _kept.Read();

    internal void Toggle()
    {
        if (Visible) Close();
        else Open(null, "");
    }

    /// <summary>Opens the window with a guild master's lessons.</summary>
    internal void Teach(string teacher, double markup) => Open(markup, teacher);

    private void Open(double? markup, string teacher)
    {
        _markup = markup;
        _sub.Text = teacher;
        _rows = "";
        Show();
        Display();
    }

    internal void Close()
    {
        if (!Visible) return;
        Hide();
        _markup = null;
        Closed?.Invoke();
    }

    internal void Turn(bool languages)
    {
        _showsLanguages = languages;
        _scroll.ScrollVertical = 0;
        Display();
        _kept.Keep();
    }

    public override void _Process(double delta)
    {
        if (Visible && State() != _state) Display();
    }

    private string State() => $"{_who.Level} {_who.PracticePoints} {_purse()} {string.Concat(_showsLanguages ? _who.Tongues.Select(t => $"{t.Key}:{t.Value} ") : _who.Skills.Select(s => $"{s.Key}{s.Value} "))}";

    private void Display()
    {
        _state = State();
        Mark(_skills, !_showsLanguages);
        Mark(_languages, _showsLanguages);
        _badge.Text = $"{_who.PracticePoints} practice point{(_who.PracticePoints == 1 ? "" : "s")}";
        _note.Text = _markup == null ? "" : "One point a lesson, plus coins above 10";
        // Rows are only made anew when others are shown, so that a click never loses its button.
        string rows = $"{_showsLanguages} {_who.Level} {_markup}";
        if (rows != _rows) Fill(rows);
        foreach (Line line in _lines)
        {
            line.Shown.Text = line.Value();
            line.Train.Visible = _markup != null;
            if (_markup == null) continue;
            string? why = line.WhyNot();
            line.Train.Disabled = why != null;
            line.Train.TooltipText = why ?? "";
            line.Train.Text = line.Price() is > 0 and var price ? "Train · " + Coins.Of(price) : "Train";
        }
    }

    private void Fill(string rows)
    {
        _rows = rows;
        Clear(_list);
        _lines.Clear();
        TrainForTest.Clear();
        if (_showsLanguages)
        {
            for (int i = 0; i < Languages.Count; i++)
            {
                int language = i;
                if (_who.Speaks(i) == 0 && _markup == null) continue;
                AddLine(Languages.Name(i), "", () => $"{_who.Speaks(language)} / {Languages.Fluent}", () => Training.WhyNoWords(_who, language, _purse(), _markup ?? 1),
                    () => _who.Speaks(language) >= Languages.Fluent ? 0 : Training.Price(_who.Speaks(language), _markup ?? 1), () => LanguageAsked?.Invoke(language));
            }
            return;
        }
        var all = Training.Lessons(_who).ToArray();
        foreach (var (title, holds) in Groups)
        {
            var group = all.Where(s => holds.Contains(s.Category)).OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToArray();
            if (group.Length == 0) continue;
            var head = new Control { CustomMinimumSize = new Vector2(0, 50) };
            _list.AddChild(head);
            Txt(head, title, 16, 4, 600, 46, 25, Gold, true);
            foreach (SkillDef skill in group)
                AddLine(skill.Name, skill.Description, () => _who.KnowsSkill(skill.Id) ? $"{_who.GetSkill(skill.Id)} / {SkillDatabase.GetCap(_who, skill.Id)}" : "not learned",
                    () => Training.WhyNoLesson(_who, skill.Id, _purse(), _markup ?? 1),
                    () => Training.WhyNoLesson(_who, skill.Id, int.MaxValue, 0) == null ? Training.Price(_who.GetSkill(skill.Id), _markup ?? 1) : 0, () => SkillAsked?.Invoke(skill.Id));
        }
    }

    private void AddLine(string name, string about, Func<string> value, Func<string?> whyNot, Func<int> price, Action train)
    {
        var row = new Panel { CustomMinimumSize = new Vector2(0, RowHigh), MouseFilter = Control.MouseFilterEnum.Pass, TooltipText = about };
        row.AddThemeStyleboxOverride("panel", Style("ffffff07", "ffffff00", 12));
        _list.AddChild(row);
        Txt(row, name, 20, 0, 420, RowHigh, 24);
        var shown = Txt(row, "", 450, 0, 220, RowHigh, 24, Gold, align: Folio.Center, bold: true);
        var button = Btn(row, "Train", 700, 5, 372, RowHigh - 10, train, size: 20);
        TrainForTest[name] = button;
        _lines.Add(new(value, whyNot, price, shown, button));
    }
}
