using static CampCheck.UI.Folio;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Shared;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The panels before the game: a welcome page or character select, and character creation. The app shows the world behind
/// them and starts the game after <see cref="CharacterConfirmed"/>.
/// </summary>
public partial class MainMenuScreen : CanvasLayer
{
    public event Action<CharacterDraft>? CharacterConfirmed;
    public event Action? QuitRequested;
    /// <summary>To the list of servers.</summary>
    internal event Action? OnlineRequested;
    /// <summary>The player wants another folder for the game's files.</summary>
    internal event Action? FilesRequested;
    internal event Action? ExpansionsRequested;
    internal event Action? PasswordRequested;
    /// <summary>The player wants to delete this one. Nothing has been asked yet.</summary>
    internal event Action<CharacterSave>? DeleteRequested;
    /// <summary>Raised when another character is chosen, before entering the world.</summary>
    internal event Action<CharacterSave>? CharacterSelected;
    /// <summary>Raised when the character being made looks different or starts elsewhere.</summary>
    internal event Action<CharacterDraft>? Making;

    private readonly IReadOnlyList<CharacterSave> _saves;
    private readonly Control _root;
    private readonly ColorRect _backdrop;
    private readonly Control _titlePage;
    private bool _overWorld;
    /// <summary>The name of the server the characters live on, or null for this computer.</summary>
    private readonly string? _server;

    /// <summary>The chosen character, once they enter the world. Null for a new one.</summary>
    public CharacterSave? SelectedSave { get; private set; }
    public bool IsCreating { get; private set; }
    public CharacterDraft CurrentDraft => Creation.Draft;
    /// <summary>The panels of character select. Null while there are no characters.</summary>
    internal CharacterSelectPage? Select { get; }
    internal CharacterCreationPage Creation { get; }
    /// <summary>The page in front of the world now.</summary>
    internal ScenePage? Scene => IsCreating ? Creation : Select;

    public MainMenuScreen(string? assetsRoot = null, IReadOnlyList<CharacterSave>? saves = null, string? server = null, Func<string, bool>? nameTaken = null)
    {
        _server = server;
        _saves = saves ?? [];
        Layer = 60;
        Name = "MainMenu";
        _root = new Control { Name = "MenuRoot", MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _backdrop = new ColorRect { Color = new Color(.018f, .025f, .040f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(_backdrop);
        _backdrop.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        if (_saves.Count == 0) _titlePage = Welcome();
        else
        {
            _root.AddChild(_titlePage = Select = new CharacterSelectPage(_saves, ShowCreation, () => QuitRequested?.Invoke(), () => OnlineRequested?.Invoke(), () => FilesRequested?.Invoke(), () => ExpansionsRequested?.Invoke(), () => DeleteRequested?.Invoke(_saves[Select!.Index]), () => PasswordRequested?.Invoke(), server));
            _settings = (Button)Select.FindChild("Expansions", true, false);
            Select.Selected += index => CharacterSelected?.Invoke(_saves[index]);
            Select.EnterPressed += () =>
            {
                SelectedSave = _saves[Select.Index];
                CharacterConfirmed?.Invoke(SelectedSave.Draft.Clone());
            };
        }
        Creation = new CharacterCreationPage(_saves, assetsRoot ?? EqAssetsIndex.ResolveAssetsRoot(), nameTaken) { Visible = false };
        _root.AddChild(Creation);
        Creation.Back += ShowTitle;
        Creation.Changed += draft => Making?.Invoke(draft);
        Creation.Confirmed += draft => CharacterConfirmed?.Invoke(draft);
    }

    private Control Welcome()
    {
        var screen = new Control { Name = "Welcome", MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(screen);
        screen.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        bool painted = TitleArt.Paint(screen, .7f);
        if (!painted) TitleArt.Night(screen);
        var name = TitleArt.Name(screen);
        // The buttons stand on a dark ground, because the painting is bright there.
        var page = Box(screen, 0, 0, 900, 262, "101219", "433a2c", 16);
        void CenterWelcome()
        {
            float unit = TitleArt.Scale(screen.Size), wide = TitleArt.NameWide * unit, middle = TitleArt.Middle(screen.Size, painted, wide);
            name.Scale = Vector2.One * unit;
            name.Position = new Vector2(middle - wide / 2, 44 * unit);
            page.Scale = Vector2.One * .74f * unit;
            page.Position = new Vector2(middle - page.Size.X * page.Scale.X / 2, 660 * unit);
        }
        screen.Resized += CenterWelcome;
        if (_server != null) Txt(page, _server, 0, 16, 900, 44, 25, "d9b468", align: Center, bold: true);
        Btn(page, "Create Character", 230, 70, 440, 82, ShowCreation, true, 30);
        Btn(page, "Change Server", 120, 172, 210, 60, () => OnlineRequested?.Invoke(), size: 24);
        _settings = Btn(page, "World Settings", 570, 172, 210, 60, () => ExpansionsRequested?.Invoke(), size: 24);
        _settings.Name = "Expansions";
        Btn(page, "Game Files", 345, 172, 210, 60, () => FilesRequested?.Invoke(), size: 24).Name = "GameFiles";
        StoneLook.Wear(page);
        CenterWelcome();
        return screen;
    }

    private Button? _settings;

    /// <summary>World Settings are for the private world, and on a server for those whom the host lets change them.</summary>
    internal bool OffersSettings
    {
        get => _settings!.Visible;
        set
        {
            if (_settings!.Visible == value) return;
            _settings.Visible = value;
            // The other two of the first page stay in the middle.
            if (Select == null) foreach (var other in _settings.GetParent().GetChildren().OfType<Button>().Where(b => b.Position.Y == _settings.Position.Y && b != _settings)) other.Position += new Vector2(value ? -112 : 112, 0);
        }
    }

    /// <summary>Character select shows the world behind it, and character creation always does.</summary>
    internal bool OverWorld
    {
        get => _overWorld;
        set
        {
            _overWorld = value;
            _backdrop.Visible = !_overWorld && !IsCreating;
        }
    }

    public void ShowTitle()
    {
        if (!IsCreating) return;
        IsCreating = false;
        Creation.Visible = false;
        _titlePage.Visible = true;
        OverWorld = _overWorld;
        if (Select == null) return;
        Select.Slide(true, .5);
        CharacterSelected?.Invoke(_saves[Select.Index]);
    }

    public void ShowCreation()
    {
        IsCreating = true;
        _titlePage.Visible = false;
        OverWorld = _overWorld;
        Creation.Slide(true, .5);
    }

    internal void Report(string text)
    {
        Select?.Report(IsCreating ? "" : text);
        Creation.Report(IsCreating ? text : "");
    }

    public void SetDraft(CharacterDraft draft) => Creation.Use(draft);

    /// <summary>For tests. Raises CharacterConfirmed when the draft is valid.</summary>
    public bool ConfirmDraftForTest() => Creation.Confirm();
    public void SelectRaceForTest(RaceId race) => Creation.Pick(race);
    public void SelectClassForTest(ClassId profession) => Creation.Pick(profession);

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!IsCreating || Creation.MouseFilter != Control.MouseFilterEnum.Stop || @event is not InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape }) return;
        ShowTitle();
        GetViewport().SetInputAsHandled();
    }
}
