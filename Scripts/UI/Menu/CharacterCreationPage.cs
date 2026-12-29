using static CampCheck.UI.Folio;
using static CampCheck.UI.MenuStyles;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Making a new character: race and class on the left, name, face, deity and attributes on the right. The character
/// stands behind it in the world, where they will start. Any race can be picked. When it cannot be the chosen class, its
/// own usual class takes over.
/// </summary>
internal sealed partial class CharacterCreationPage : ScenePage
{
    private const int LeftWidth = 740, RightWidth = 676;
    private const string Soft = "bdb4a4", Dim = "968d7e", Alarm = "f27b6b";

    private readonly IReadOnlyList<CharacterSave> _saves;
    /// <summary>Whether somebody else on the server has the name.</summary>
    private readonly Func<string, bool>? _nameTaken;
    private readonly Random _random = new();
    private readonly FaceGallery _gallery;
    private readonly Control _left = new(), _right = new(), _bottom = new();
    private readonly Dictionary<RaceId, (Button Row, Control Mark, Label Text)> _races = new();
    private readonly Dictionary<ClassId, (Button Card, ClassPicture Picture, Label Name)> _classes = new();
    private readonly Dictionary<GenderId, Button> _genders = new();
    private readonly Dictionary<StatId, (Label Total, Label Bonus, Button Minus, Button Plus)> _stats = new();
    private readonly List<(Button Button, TextureRect Picture)> _faces = new();
    private readonly Dictionary<Outfit, Button> _outfits = new();
    private readonly LineEdit _name;
    private readonly OptionButton _deity;
    private readonly Label _race, _class, _deityText, _points, _zone, _title, _hall, _status, _problem;
    private readonly Button _create;
    private Tween? _tween;
    private string _seen = "";
    private int _facesOf = -1;

    internal event Action? Back;
    internal event Action<CharacterDraft>? Confirmed;
    /// <summary>Raised when the one in the world has to look different or stand somewhere else.</summary>
    internal event Action<CharacterDraft>? Changed;
    internal CharacterDraft Draft { get; private set; } = CharacterCreationRules.CreateDefault();
    /// <summary>What the figure is shown in. It is no part of the draft, so that it can never come into the game.</summary>
    internal Outfit Outfit { get; private set; } = PreviewGear.Usual;
    /// <summary>True once the buttons show the faces of the chosen race.</summary>
    internal bool FacesReady { get; private set; }

    internal CharacterCreationPage(IReadOnlyList<CharacterSave> saves, string assetsRoot, Func<string, bool>? nameTaken = null)
    {
        Name = "CharacterCreation";
        _saves = saves;
        _nameTaken = nameTaken;
        MouseFilter = MouseFilterEnum.Stop;
        AddChild(_gallery = new FaceGallery(assetsRoot));
        Shade(this, Side.Left, .95f, 1500, .84f);
        Shade(this, Side.Right, .95f, 1400, .84f);
        Shade(this, Side.Bottom, .80f, 560);
        foreach (var part in new[] { _left, _right, _bottom })
        {
            part.MouseFilter = MouseFilterEnum.Ignore;
            AddChild(part);
        }

        Txt(_left, "EverQuest", Margin, 48, 900, 104, 72, Gold, true, space: 4);
        Txt(_left, "CREATE A CHARACTER", Margin + 4, 152, 700, 40, 22, "c9a662", bold: true, space: 6);
        Section(_left, "Race", Margin, 226, LeftWidth);
        int i = 0;
        foreach (var race in Enum.GetValues<RaceId>())
        {
            const int w = 240, h = 46;
            var row = Plain(_left, "", Margin + i % 3 * (w + 10), 272 + i / 3 * (h + 5), w, h, () => Pick(race));
            row.Name = "Race" + race;
            var mark = Glow(row, w, h);
            _races[race] = (row, mark, Txt(row, "", 22, 0, w - 22, h, 25, White, true));
            i++;
        }
        _race = Note(_left, Margin, 532, LeftWidth, 60);

        Section(_left, "Class", Margin, 610, LeftWidth);
        i = 0;
        foreach (var profession in Enum.GetValues<ClassId>())
        {
            const int w = 88, h = 196;
            var card = Plain(_left, "", Margin + i % 8 * (w + 5), 666 + i / 8 * (h + 22), w, h, () => Pick(profession));
            card.Name = "Class" + profession;
            var picture = At(card, new ClassPicture(profession), 5, 5, w - 10, 156);
            // The longest names reach into the gaps beside the card.
            var label = Txt(card, ClassicCharacterData.GetClass(profession).Name, -12, 162, w + 24, 32, profession == ClassId.ShadowKnight ? 12 : 13, Soft, align: Center, bold: true);
            _classes[profession] = (card, picture, label);
            i++;
        }
        _class = Note(_left, Margin, 1108, LeftWidth, 88);
        Section(_left, "Preview Equipment", Margin, 1204, LeftWidth);
        foreach (var outfit in Enum.GetValues<Outfit>())
        {
            var button = _outfits[outfit] = Choice(Btn(_left, outfit.ToString(), Margin + (int)outfit * 150, 1250, 140, 52, () => Pick(outfit), size: 19));
            button.Name = "Outfit" + outfit;
        }
        var leave = Plain(_left, "Back", Margin - 24, 0, 170, 64, () => Back?.Invoke(), 25);
        leave.Alignment = HorizontalAlignment.Left;

        // The right side is laid out from its own left edge.
        Section(_right, "Name", 0, 64, RightWidth);
        _name = At(_right, new LineEdit { MaxLength = CharacterCreationRules.MaxNameLength, PlaceholderText = "Enter a name" }, 0, 110, 476, 76);
        Field(_name, 32);
        foreach (string state in new[] { "normal", "focus" })
        {
            var style = Style("0a0c12b0", state == "normal" ? "5a4a30" : Gold, 6);
            style.ContentMarginLeft = 20;
            _name.AddThemeStyleboxOverride(state, style);
        }
        _name.TextChanged += text => { Draft.Name = text; Refresh(); };
        _name.TextSubmitted += _ => Confirm();
        Choice(Btn(_right, "Random", 492, 110, 184, 76, RandomName));
        foreach (var gender in CharacterCreationRules.GetGenders())
            _genders[gender] = Choice(Btn(_right, gender.ToString(), gender == GenderId.Male ? 0 : 342, 204, 334, 60, () => Pick(gender)));

        Section(_right, "Face", 0, 290, RightWidth);
        for (int f = 0; f < ClassicCharacterData.DefaultFaceCount; f++)
        {
            int index = f;
            var button = Choice(Btn(_right, "", f % 4 * 172, 336 + f / 4 * 172, 160, 160, () => PickFace(index)));
            button.Name = $"Face{f}";
            _faces.Add((button, At(button, Picture(null), 4, 4, 152, 152)));
        }

        Section(_right, "Deity", 0, 692, RightWidth);
        _deity = At(_right, new Dropdown { FitToLongestItem = false, ClipText = true }, 0, 736, RightWidth, 62);
        Field(_deity);
        foreach (string state in new[] { "normal", "hover", "pressed" })
        {
            var style = Style("0a0c12b0", state == "normal" ? "5a4a30" : Gold, 6);
            style.ContentMarginLeft = 20;
            _deity.AddThemeStyleboxOverride(state, style);
        }
        _deity.ItemSelected += index => { Draft.Deity = Deities[(int)index]; Refresh(); };
        _deityText = Note(_right, 0, 804, RightWidth, 60);

        Section(_right, "Attributes", 0, 884, RightWidth);
        _points = Txt(_right, "", 0, 926, RightWidth, 36, 21, Green, bold: true);
        i = 0;
        foreach (var stat in StatIds.All)
        {
            int y = 968 + i++ * 50;
            var row = At(_right, new Control(), 0, y, 400, 44);
            row.TooltipText = $"{StatIds.DisplayName(stat)}\n{StatIds.Summary(stat)}";
            Txt(row, StatIds.DisplayName(stat), 0, 0, 400, 44, 25, "d8d0c0");
            _stats[stat] = (Txt(_right, "", 400, y, 80, 44, 27, White, align: Right, bold: true), Txt(_right, "", 488, y, 62, 44, 22, Gold),
                Choice(Btn(_right, "−", 572, y, 48, 44, () => Spend(stat, -1))), Choice(Btn(_right, "+", 628, y, 48, 44, () => Spend(stat, 1))));
        }

        _zone = Outline(Txt(_bottom, "", -600, -388, 1200, 40, 25, "d9b468", align: Center, bold: true, space: 6));
        _title = Outline(Txt(_bottom, "", -600, -350, 1200, 84, 58, White, true, Center));
        _hall = Outline(Txt(_bottom, "", -600, -266, 1200, 38, 23, "cfc6b5", align: Center));
        _create = Main(_bottom, "Create Character", -250, -204, 500, 100, () => Confirm());
        _create.Name = "CreateCharacter";
        _problem = Outline(Txt(_bottom, "", -470, -96, 940, 64, 21, Alarm, align: Center, wrap: true));
        _status = Outline(Txt(_bottom, "", -600, -440, 1200, 46, 25, "e8cf97", align: Center));

        Resized += Arrange;
        void Arrange()
        {
            float scale = PanelScale;
            foreach (var part in new[] { _left, _right, _bottom }) part.Scale = Vector2.One * scale;
            _right.Position = new Vector2(Size.X - (Margin + RightWidth) * scale, 0);
            _bottom.Position = new Vector2(Size.X / 2, Size.Y);
            leave.Position = new Vector2(Margin - 22, Size.Y / scale - 118);
        }
        _ready = Arrange;
        Sanitize();
        Refresh();
    }

    private readonly Action _ready;
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _ready();
        Expansions.Changed += Reopen;
    }

    public override void _ExitTree() => Expansions.Changed -= Reopen;

    /// <summary>An expansion was opened or closed, and with it races and classes.</summary>
    private void Reopen()
    {
        Sanitize();
        Refresh();
    }

    private static Label Note(Control parent, int x, int y, int w, int h)
    {
        var note = Txt(parent, "", x, y, w, h, 20, Soft, wrap: true);
        note.VerticalAlignment = VerticalAlignment.Top;
        return note;
    }

    private static Button Choice(Button button)
    {
        foreach (var (state, fill, edge) in new[] { ("hover", "2a2417d0", "b98f48"), ("pressed", "4a3719e0", Gold), ("disabled", "0a0c1260", "2a241a") })
            button.AddThemeStyleboxOverride(state, Style(fill, edge, 6));
        Chosen(button, false);
        return button;
    }

    private static void Chosen(Button button, bool on)
    {
        button.AddThemeStyleboxOverride("normal", on ? Style("3a2d16d8", Gold, 6) : Style("0a0c12a0", "3d3323", 6));
        button.AddThemeColorOverride("font_color", new Color(on ? Gold : "c3bbab"));
    }

    // ------------------------------------------------------------------ choices

    private IReadOnlyList<int> Faces => CharacterCreationRules.GetFaces(Draft.Race, Draft.Gender);
    private IReadOnlyList<DeityId> Deities => CharacterCreationRules.GetAvailableDeities(Draft.Race, Draft.Class);

    internal void Use(CharacterDraft draft)
    {
        Draft = draft.Clone();
        Draft.DeityHome = true;
        Sanitize();
        Refresh();
    }

    internal void Pick(RaceId race)
    {
        if (!CharacterCreationRules.GetAvailableRaces().Contains(race)) return;
        Draft.Race = race;
        Sanitize();
        Refresh();
    }

    internal void Pick(GenderId gender)
    {
        Draft.Gender = gender;
        Refresh();
    }

    internal void PickFace(int index)
    {
        if (index < Faces.Count) Draft.FaceIndex = Faces[index];
        Refresh();
    }

    internal void Pick(ClassId profession)
    {
        if (!CharacterCreationRules.GetAvailableClasses(Draft.Race).Contains(profession)) return;
        Draft.Class = profession;
        Sanitize();
        Refresh();
    }

    internal void Pick(Outfit outfit)
    {
        if (PreviewGear.WhyClosed(outfit) != null) return;
        Outfit = outfit;
        Refresh();
    }

    private void RandomName()
    {
        string old = Draft.Name;
        for (int i = 0; i < 6 && Draft.Name.Equals(old, StringComparison.OrdinalIgnoreCase); i++)
            Draft.Name = CharacterCreationRules.SuggestName(Draft.Race, Draft.Gender, _random);
        Refresh();
    }

    private void Spend(StatId stat, int points)
    {
        int value = Draft.BonusIn(stat) + points;
        if (value < 0 || points > 0 && Draft.TotalBonusPoints >= CharacterCreationRules.BonusAttributePoints) return;
        Draft.SetBonus(stat, value);
        Refresh();
    }

    /// <summary>Whatever the race cannot have is replaced by what it usually has.</summary>
    private void Sanitize()
    {
        if (!CharacterCreationRules.GetAvailableRaces().Contains(Draft.Race)) Draft.Race = RaceId.WoodElf;
        if (!CharacterCreationRules.GetAvailableClasses(Draft.Race).Contains(Draft.Class)) Draft.Class = CharacterCreationRules.GetDefaultClass(Draft.Race);
        if (!Deities.Contains(Draft.Deity) && Deities.Count > 0) Draft.Deity = Deities[0];
        if (PreviewGear.WhyClosed(Outfit) != null) Outfit = Outfit.Champion;
        Draft.Name ??= "";
        int left = CharacterCreationRules.BonusAttributePoints;
        foreach (var stat in StatIds.All)
        {
            int kept = Math.Clamp(Draft.BonusIn(stat), 0, left);
            if (kept != Draft.BonusIn(stat)) Draft.SetBonus(stat, kept);
            left -= kept;
        }
    }

    internal bool Confirm()
    {
        if (_leaving) return false;
        Draft.Name = _name.Text.Trim();
        Sanitize();
        Refresh();
        if (_create.Disabled) return false;
        if (_nameTaken?.Invoke(Draft.Name) == true || _saves.Any(c => c.Draft.Name.Equals(Draft.Name, StringComparison.OrdinalIgnoreCase)))
        {
            _problem.Text = "That name is already in use.";
            return false;
        }
        Confirmed?.Invoke(Draft.Clone());
        return true;
    }

    // ------------------------------------------------------------------ what is shown

    private void Refresh()
    {
        if (!Faces.Contains(Draft.FaceIndex)) Draft.FaceIndex = Faces[0];
        var race = ClassicCharacterData.GetRace(Draft.Race);
        var profession = ClassicCharacterData.GetClass(Draft.Class);
        var able = CharacterCreationRules.GetAvailableClasses(Draft.Race);
        foreach (var (id, (row, mark, text)) in _races)
        {
            mark.Visible = id == Draft.Race;
            int era = ClassicCharacterData.Era(id);
            row.Disabled = !Expansions.Has(era);
            row.TooltipText = row.Disabled ? $"Comes with {Expansions.Names[era]}, which is not open." : "";
            row.Modulate = new Color(1f, 1f, 1f, row.Disabled ? .3f : 1f);
            text.Text = ClassicCharacterData.GetRace(id).Name;
        }
        foreach (var (id, (card, picture, label)) in _classes)
        {
            bool chosen = id == Draft.Class;
            card.Disabled = !able.Contains(id);
            card.TooltipText = ClassicCharacterData.IsValidCombo(Draft.Race, id) ? CharacterCreationRules.WhyClosed(Draft.Race, id) ?? "" : "";
            card.Modulate = card.Disabled ? new Color(1f, 1f, 1f, .22f) : Colors.White;
            picture.SelfModulate = chosen || card.Disabled ? Colors.White : new Color(.78f, .78f, .78f);
            picture.Moves = chosen && IsVisibleInTree();
            label.AddThemeColorOverride("font_color", new Color(chosen ? Gold : Soft));
            card.AddThemeStyleboxOverride("normal", chosen ? Style("3a2d16b0", Gold, 6) : Style("00000000", "00000000", 6));
        }
        _race.Text = race.Note;
        _race.TooltipText = ClassicCharacterData.SightOf(Draft.Race) switch
        {
            NightSight.Ultravision => "Ultravision: sees very well in the dark.", NightSight.Infravision => "Infravision: sees better in the dark.",
            _ => "Sees little in the dark without a light or a spell.",
        };
        _class.Text = profession.Role;
        foreach (var (gender, button) in _genders) Chosen(button, gender == Draft.Gender);
        foreach (var (outfit, button) in _outfits)
        {
            string? closedOutfit = PreviewGear.WhyClosed(outfit);
            button.Disabled = closedOutfit != null;
            button.TooltipText = (closedOutfit ?? PreviewGear.Describe(outfit)) + (outfit == Outfit.Newcomer ? "" : "\nOnly to look at. You start with what a newcomer has.");
            Chosen(button, outfit == Outfit);
        }
        for (int i = 0; i < _faces.Count; i++)
        {
            _faces[i].Button.Visible = i < Faces.Count;
            Chosen(_faces[i].Button, i < Faces.Count && Faces[i] == Draft.FaceIndex);
        }

        if (_name.Text != Draft.Name)
        {
            _name.Text = Draft.Name;
            _name.CaretColumn = Draft.Name.Length;
        }
        _deity.Clear();
        foreach (var deity in Deities) _deity.AddItem(ClassicCharacterData.GetDeity(deity).DisplayName);
        _deity.Selected = Math.Max(0, Deities.ToList().IndexOf(Draft.Deity));
        var god = ClassicCharacterData.GetDeity(Draft.Deity);
        _deityText.Text = god.Summary;

        int left = CharacterCreationRules.BonusAttributePoints - Draft.TotalBonusPoints;
        _points.Text = left == 0 ? "All points spent" : $"{left} of {CharacterCreationRules.BonusAttributePoints} points left to spend";
        _points.AddThemeColorOverride("font_color", new Color(left == 0 ? Green : Gold));
        var totals = CharacterCreationRules.GetStartingStatsWithBonus(Draft);
        foreach (var (stat, (total, bonus, minus, plus)) in _stats)
        {
            int added = Draft.BonusIn(stat);
            total.Text = totals[stat].ToString();
            bonus.Text = added > 0 ? $"+{added}" : "";
            minus.Disabled = added <= 0;
            plus.Disabled = left <= 0;
        }

        var start = StartLocationResolver.Get(Draft);
        _zone.Text = start.ZoneName.ToUpperInvariant();
        _title.Text = $"{race.Name} {profession.Name}";
        _hall.Text = start.CityName == start.ZoneName ? "" : $"Starting in {start.CityName}";
        var problems = CharacterCreationRules.Validate(Draft).ToList();
        if (CharacterCreationRules.WhyClosed(Draft.Race, Draft.Class) is { } closed) problems.Add(closed);
        _problem.Text = string.Join("  ", problems);
        _create.Disabled = problems.Count > 0;

        string look = $"{Draft.Race}|{Draft.Class}|{Draft.Gender}|{Draft.FaceIndex}|{start.ZoneCode}|{start.EqX}|{Outfit}|{(Outfit == Outfit.Legend ? Expansions.Open : 0)}";
        if (look == _seen || !IsVisibleInTree()) return;
        _seen = look;
        // The one on the set is complete already, whatever is still to be filled in here.
        var whole = Draft.Clone();
        whole.Name = "Newcomer";
        foreach (var stat in StatIds.All) whole.SetBonus(stat, stat == StatId.Stamina ? CharacterCreationRules.BonusAttributePoints : 0);
        Changed?.Invoke(whole);
        _ = ShowFacesAsync();
    }

    private async Task ShowFacesAsync()
    {
        int key = (int)Draft.Race * 2 + (int)Draft.Gender;
        if (key == _facesOf) return;
        _facesOf = key;
        FacesReady = false;
        if (_gallery.Ready(Draft.Race, Draft.Gender) == null)
            foreach (var (_, picture) in _faces) picture.Modulate = new Color(1f, 1f, 1f, .25f);
        var pictures = _gallery.Ready(Draft.Race, Draft.Gender) ?? await _gallery.TakeAsync(Draft.Race, Draft.Gender);
        if (!IsInstanceValid(this) || key != _facesOf) return;
        for (int i = 0; i < _faces.Count; i++)
        {
            _faces[i].Picture.Texture = pictures != null && i < pictures.Length ? pictures[i] : null;
            // Without a model there is only the number.
            _faces[i].Button.Text = pictures == null ? $"{i + 1}" : "";
            CreateTween().TweenProperty(_faces[i].Picture, "modulate:a", 1f, .2);
        }
        FacesReady = true;
        _ = _gallery.TakeAllAsync();
    }

    /// <summary>Gets everybody's portraits ready before this page is open.</summary>
    internal Task PrepareFacesAsync() => _gallery.TakeAllAsync();

    /// <summary>A line above the title, for a zone that has to be prepared or did not load.</summary>
    internal void Report(string text) => _status.Text = text;

    private bool _leaving;

    /// <summary>The panels slide in from their edges, or back out.</summary>
    internal void Slide(bool shown, double seconds)
    {
        _leaving = !shown;
        MouseFilter = shown ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore;
        _tween?.Kill();
        _tween = CreateTween().SetParallel();
        if (shown)
        {
            Visible = true;
            Modulate = Colors.Transparent;
            _seen = "";
            Refresh();
        }
        _tween.TweenProperty(this, "modulate:a", shown ? 1f : 0f, seconds);
        if (shown) _left.Position = new Vector2(-60f, 0f);
        _tween.TweenProperty(_left, "position:x", shown ? 0f : -60f, seconds)
            .SetTrans(Tween.TransitionType.Cubic).SetEase(shown ? Tween.EaseType.Out : Tween.EaseType.In);
    }
}
