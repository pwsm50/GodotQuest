using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Bottom-center combat action bar: spells, bard songs, melee abilities and disciplines learned by the
/// character, plus a cast bar, active song/pet/target readout and cooldown display. Slots come from
/// AbilityDatabase for the character's class filtered by CharacterState.KnownAbilityIds. Auto-granted
/// level 1-20 abilities fill the first pages; scrolls bought from guild merchants (level 21+) appear
/// after purchase. Hotkeys: 1-9, 0, -, =; PageUp/PageDown or the mouse wheel over the bar change pages.
/// The lead can disable built-in hotkeys with HotkeysEnabled = false and call ActivateSlot directly.
/// </summary>
public partial class ActionBarUI : CanvasLayer
{
    public const int SlotsPerPage = 12;

    private static readonly Key[] SlotKeys =
    {
        Key.Key1, Key.Key2, Key.Key3, Key.Key4, Key.Key5, Key.Key6,
        Key.Key7, Key.Key8, Key.Key9, Key.Key0, Key.Minus, Key.Equal,
    };

    private readonly CharacterState _character;
    private readonly CombatEngine _engine;
    private readonly List<AbilityDef> _known = new();
    private readonly List<AbilityDef> _pageItems = new();
    private readonly Button[] _slotButtons = new Button[SlotsPerPage];
    private readonly Label[] _keyLabels = new Label[SlotsPerPage];
    private readonly Label[] _kindLabels = new Label[SlotsPerPage];
    private readonly Label[] _nameLabels = new Label[SlotsPerPage];
    private readonly Label[] _footLabels = new Label[SlotsPerPage];

    private Control _root = null!;
    private PanelContainer _barPanel = null!;
    private HBoxContainer _slotRow = null!;
    private Label _targetLabel = null!;
    private Label _petLabel = null!;
    private Label _songLabel = null!;
    private Label _pageLabel = null!;
    private Label _feedbackLabel = null!;
    private Label _castLabel = null!;
    private ProgressBar _castBar = null!;

    private int _page;
    private int _pageCount = 1;
    private float _refreshTimer;
    private float _feedbackSecondsLeft;
    private bool _subscribed;
    private bool _dirty = true;

    /// <summary>Slot buttons on the current page (null entries are empty slots).</summary>
    public IReadOnlyList<AbilityDef> Slots => _pageItems;
    /// <summary>Number of filled slots on the current page (0..12).</summary>
    public int SlotCount => _pageItems.Count;
    /// <summary>All known abilities for this character's class, across every page, sorted by level then name.</summary>
    public IReadOnlyList<AbilityDef> AllKnownAbilities => _known;
    public int TotalKnownCount => _known.Count;
    public int Page => _page;
    public int PageCount => _pageCount;
    public bool HotkeysEnabled { get; set; } = true;
    public bool CastBarVisible => _castBar != null && _castBar.Visible;
    public string CastBarText => _castLabel?.Text ?? "";
    public string CurrentCastName => _engine.ActiveCast?.Name ?? "";
    public string FeedbackText => _feedbackLabel?.Text ?? "";
    public Button? SlotButtonForTest(int index) => index >= 0 && index < SlotsPerPage ? _slotButtons[index] : null;

    public ActionBarUI(CharacterState character, CombatEngine engine)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        Name = "ActionBarUI";
        Layer = 12;
        BuildUi();
        _engine.Message += OnEngineMessage;
        _character.Changed += OnCharacterChanged;
        _subscribed = true;
        Refresh();
        SetProcess(true);
        SetProcessUnhandledInput(true);
    }

    private static Label MakeLabel(string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left)
    {
        Label label = UiKit.Label(text, size, color, true);
        label.HorizontalAlignment = align;
        return label;
    }

    private static StyleBoxFlat SlotStyle(Color bg, Color border)
    {
        return new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = border,
            BorderWidthLeft = 1,
            BorderWidthTop = 1,
            BorderWidthRight = 1,
            BorderWidthBottom = 1,
            CornerRadiusTopLeft = 6,
            CornerRadiusTopRight = 6,
            CornerRadiusBottomLeft = 6,
            CornerRadiusBottomRight = 6,
            ContentMarginLeft = 2,
            ContentMarginTop = 2,
            ContentMarginRight = 2,
            ContentMarginBottom = 2,
        };
    }

    private void BuildUi()
    {
        _root = new Control { Name = "ActionBarRoot", MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        _barPanel = new PanelContainer { Name = "ActionBarPanel", MouseFilter = Control.MouseFilterEnum.Stop };
        _barPanel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelBg, UiKit.PanelBorder, 10, 2, 10));
        _barPanel.GuiInput += OnBarGuiInput;
        _root.AddChild(_barPanel);
        UiKit.Place(_barPanel, Control.LayoutPreset.CenterBottom, -750, -198, 750, -20);

        var column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 4);
        _barPanel.AddChild(column);

        var statusRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        statusRow.AddThemeConstantOverride("separation", 14);
        _targetLabel = MakeLabel("No target", 15, UiKit.Text);
        _petLabel = MakeLabel("", 15, UiKit.Good);
        _songLabel = MakeLabel("", 15, UiKit.Accent);
        _pageLabel = MakeLabel("Page 1/1", 14, UiKit.Muted, HorizontalAlignment.Right);
        statusRow.AddChild(_targetLabel);
        statusRow.AddChild(UiKit.Spacer());
        statusRow.AddChild(_petLabel);
        statusRow.AddChild(_songLabel);
        statusRow.AddChild(_pageLabel);
        column.AddChild(statusRow);

        _castBar = UiKit.Progress(UiKit.Gold, 16);
        _castBar.MouseFilter = Control.MouseFilterEnum.Ignore;
        _castBar.Visible = false;
        _castLabel = MakeLabel("", 13, UiKit.Text, HorizontalAlignment.Center);
        _castLabel.VerticalAlignment = VerticalAlignment.Center;
        _castLabel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _castLabel.OffsetTop = -2;
        _castBar.AddChild(_castLabel);
        column.AddChild(_castBar);

        _slotRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        _slotRow.AddThemeConstantOverride("separation", 4);
        column.AddChild(_slotRow);

        for (int i = 0; i < SlotsPerPage; i++)
            BuildSlot(i);

        var footer = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        footer.AddThemeConstantOverride("separation", 10);
        _feedbackLabel = MakeLabel("", 14, UiKit.Gold);
        var hint = MakeLabel("1-9 0 - = use  |  PgUp/PgDn or wheel: page", 12, UiKit.Muted, HorizontalAlignment.Right);
        footer.AddChild(_feedbackLabel);
        footer.AddChild(UiKit.Spacer());
        footer.AddChild(hint);
        column.AddChild(footer);
    }

    private void BuildSlot(int index)
    {
        var button = new Button
        {
            Name = $"Slot{index + 1}",
            CustomMinimumSize = new Vector2(110, 70),
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop,
            ClipText = true,
        };
        var border = new Color(0.34f, 0.30f, 0.23f, 0.95f);
        button.AddThemeStyleboxOverride("normal", SlotStyle(new Color(0.07f, 0.09f, 0.125f, 0.94f), border));
        button.AddThemeStyleboxOverride("hover", SlotStyle(new Color(0.11f, 0.145f, 0.195f, 0.98f), UiKit.Gold));
        button.AddThemeStyleboxOverride("pressed", SlotStyle(new Color(0.16f, 0.14f, 0.09f, 0.98f), UiKit.Gold));
        button.AddThemeStyleboxOverride("disabled", SlotStyle(new Color(0.05f, 0.06f, 0.08f, 0.80f), new Color(0.2f, 0.2f, 0.2f, 0.8f)));
        button.GuiInput += OnBarGuiInput;

        var content = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        content.AddThemeConstantOverride("separation", 0);
        content.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        content.OffsetLeft = 5;
        content.OffsetTop = 3;
        content.OffsetRight = -5;
        content.OffsetBottom = -3;
        button.AddChild(content);

        var top = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        top.AddThemeConstantOverride("separation", 2);
        var keyLabel = MakeLabel(KeyLabel(index), 13, UiKit.Gold);
        var kindLabel = MakeLabel("", 10, UiKit.Muted, HorizontalAlignment.Right);
        top.AddChild(keyLabel);
        top.AddChild(UiKit.Spacer());
        top.AddChild(kindLabel);
        content.AddChild(top);

        var nameLabel = MakeLabel("", 13, UiKit.Text, HorizontalAlignment.Center);
        nameLabel.ClipText = true;
        content.AddChild(nameLabel);

        var footLabel = MakeLabel("", 11, UiKit.Muted, HorizontalAlignment.Center);
        footLabel.ClipText = true;
        content.AddChild(footLabel);

        int slot = index;
        button.Pressed += () => ActivateSlot(slot);
        _slotButtons[index] = button;
        _keyLabels[index] = keyLabel;
        _kindLabels[index] = kindLabel;
        _nameLabels[index] = nameLabel;
        _footLabels[index] = footLabel;
        _slotRow.AddChild(button);
    }

    private static string KeyLabel(int index)
    {
        if (index >= 0 && index <= 8) return (index + 1).ToString();
        return index switch { 9 => "0", 10 => "-", 11 => "=", _ => "?" };
    }

    private static string KindBadge(AbilityDef ability)
    {
        return ability.Kind switch
        {
            AbilityKind.Spell => "SPELL",
            AbilityKind.Song => "SONG",
            AbilityKind.Ability => "ABILITY",
            AbilityKind.Instrument => "INSTR",
            _ => "",
        };
    }

    private static string FootText(AbilityDef ability)
    {
        if (ability.ManaCost > 0f) return $"{ability.ManaCost:0} mana";
        if (ability.Kind == AbilityKind.Song) return "song";
        if (ability.Kind == AbilityKind.Ability) return "instant";
        return ability.CastTimeSeconds > 0.001f ? $"{ability.CastTimeSeconds:0.#}s" : "instant";
    }

    private static string BuildTooltip(AbilityDef ability)
    {
        var lines = new List<string>
        {
            $"{ability.Name}  (L{ability.Level} {ability.Kind})",
        };
        if (ability.ManaCost > 0f) lines.Add($"Mana: {ability.ManaCost:0}");
        if (ability.CastTimeSeconds > 0.001f) lines.Add($"Cast time: {ability.CastTimeSeconds:0.#}s");
        else lines.Add("Instant");
        if (ability.RecastSeconds > 0.001f) lines.Add($"Recast: {ability.RecastSeconds:0.#}s");
        if (ability.DurationSeconds > 0.001f) lines.Add($"Duration: {ability.DurationSeconds:0}s");
        if (ability.School != MagicSchool.None) lines.Add($"School: {ability.School}");
        if (ability.Kind == AbilityKind.Song && ability.InstrumentType != BardInstrument.None)
            lines.Add($"Instrument: {ability.InstrumentType}");
        if (ability.TargetType != AbilityTarget.Self) lines.Add($"Target: {ability.TargetType}");
        if (!string.IsNullOrWhiteSpace(ability.Description)) lines.Add(ability.Description);
        return string.Join("\n", lines);
    }

    private void OnCharacterChanged() => _dirty = true;

    private void OnEngineMessage(string message)
    {
        ShowFeedback(message);
    }

    private void ShowFeedback(string message)
    {
        if (_feedbackLabel == null) return;
        _feedbackLabel.Text = message ?? "";
        _feedbackSecondsLeft = string.IsNullOrWhiteSpace(message) ? 0f : 4f;
    }

    /// <summary>Rebuilds the known-ability list and slot labels. Safe to call headless or at any time.</summary>
    public void Refresh()
    {
        var knownIds = new HashSet<string>(_character.KnownAbilityIds, StringComparer.OrdinalIgnoreCase);
        _known.Clear();
        foreach (AbilityDef ability in AbilityDatabase.ForClass(_character.Class.ToString()))
        {
            if (knownIds.Contains(ability.Id)) _known.Add(ability);
        }
        _known.Sort(static (a, b) =>
        {
            int level = a.Level.CompareTo(b.Level);
            if (level != 0) return level;
            int kind = a.Kind.CompareTo(b.Kind);
            if (kind != 0) return kind;
            return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        });

        _pageCount = Math.Max(1, (_known.Count + SlotsPerPage - 1) / SlotsPerPage);
        _page = Math.Clamp(_page, 0, _pageCount - 1);
        _pageItems.Clear();
        int start = _page * SlotsPerPage;
        for (int offset = 0; offset < SlotsPerPage; offset++)
        {
            int index = start + offset;
            if (index >= _known.Count) break;
            _pageItems.Add(_known[index]);
        }

        for (int i = 0; i < SlotsPerPage; i++)
        {
            Button button = _slotButtons[i];
            if (i >= _pageItems.Count)
            {
                button.Visible = false;
                button.TooltipText = "";
                button.Modulate = new Color(1f, 1f, 1f, 1f);
                _nameLabels[i].Text = "";
                _kindLabels[i].Text = "";
                _footLabels[i].Text = "";
                continue;
            }
            AbilityDef ability = _pageItems[i];
            button.Visible = true;
            button.TooltipText = BuildTooltip(ability);
            _keyLabels[i].Text = KeyLabel(i);
            _kindLabels[i].Text = KindBadge(ability);
            _kindLabels[i].AddThemeColorOverride("font_color", ability.Kind switch
            {
                AbilityKind.Spell => UiKit.Accent,
                AbilityKind.Song => new Color(0.78f, 0.62f, 0.95f, 1f),
                AbilityKind.Ability => UiKit.Gold,
                _ => UiKit.Muted,
            });
            _nameLabels[i].Text = ability.Name;
            _nameLabels[i].TooltipText = ability.Name;
        }

        _pageLabel.Text = _known.Count == 0
            ? "No abilities yet"
            : $"Page {_page + 1}/{_pageCount}  ({_known.Count} known)";
        _dirty = false;
        UpdateLive();
    }

    public void SetPage(int page)
    {
        int count = Math.Max(1, (_known.Count + SlotsPerPage - 1) / SlotsPerPage);
        if (_known.Count == 0 && _dirty) Refresh();
        count = Math.Max(1, (_known.Count + SlotsPerPage - 1) / SlotsPerPage);
        int clamped = Math.Clamp(page, 0, count - 1);
        if (clamped == _page && _pageItems.Count > 0) return;
        _page = clamped;
        Refresh();
    }

    public void NextPage() => SetPage(WrapPage(_page + 1));
    public void PreviousPage() => SetPage(WrapPage(_page - 1));

    private int WrapPage(int page)
    {
        int count = Math.Max(1, (_known.Count + SlotsPerPage - 1) / SlotsPerPage);
        return ((page % count) + count) % count;
    }

    /// <summary>Activates the visible slot at index (0-based: key 1 is index 0) for the current page.</summary>
    public bool ActivateSlot(int index)
    {
        if (index < 0 || index >= _pageItems.Count) return false;
        AbilityDef ability = _pageItems[index];
        bool used = _engine.TryUseAbility(ability.Id);
        if (!used)
        {
            // TryUseAbility sends its own failure reason through CombatEngine.Message; make sure the bar
            // still gives visible feedback if no subscriber exists or the reason was empty.
            if (string.IsNullOrWhiteSpace(_feedbackLabel.Text) || _feedbackSecondsLeft <= 0f)
            {
                string reason = _engine.IsAbilityReady(ability.Id, out string why) ? "Ability failed." : why;
                ShowFeedback(reason);
            }
        }
        UpdateLive();
        return used;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _refreshTimer -= dt;
        if (_refreshTimer <= 0f || _dirty)
        {
            _refreshTimer = 0.25f;
            Refresh();
        }
        else
        {
            UpdateLive();
        }

        if (_feedbackSecondsLeft > 0f)
        {
            _feedbackSecondsLeft -= dt;
            if (_feedbackSecondsLeft <= 0f) _feedbackLabel.Text = "";
        }
    }

    private void UpdateLive()
    {
        if (_targetLabel == null) return;
        CombatMob? target = _engine.Target;
        _targetLabel.Text = target != null && target.IsAlive
            ? $"Target: {target.Name}  {target.Hp}/{target.MaxHp}  (L{target.Level})"
            : "No target  |  Tab: next target  |  H: talk / hail";

        PetState? pet = _engine.Pet;
        _petLabel.Text = pet != null && pet.IsAlive ? $"Pet: {pet.Name}  {pet.Hp}/{pet.MaxHp}" : "";

        AbilityDef? song = _engine.ActiveSong;
        _songLabel.Text = song != null ? $"Song: {song.Name}" : "";

        for (int i = 0; i < _pageItems.Count && i < SlotsPerPage; i++)
        {
            AbilityDef ability = _pageItems[i];
            float cooldown = _engine.GetCooldownRemaining(ability.Id);
            bool activeSong = song != null && string.Equals(song.Id, ability.Id, StringComparison.OrdinalIgnoreCase);
            bool casting = _engine.ActiveCast != null && string.Equals(_engine.ActiveCast.Id, ability.Id, StringComparison.OrdinalIgnoreCase);
            if (activeSong) _slotButtons[i].Modulate = new Color(1.18f, 1.08f, 0.72f, 1f);
            else if (casting) _slotButtons[i].Modulate = new Color(0.80f, 0.92f, 1.20f, 1f);
            else if (cooldown > 0.05f) _slotButtons[i].Modulate = new Color(0.58f, 0.58f, 0.62f, 1f);
            else _slotButtons[i].Modulate = new Color(1f, 1f, 1f, 1f);

            string foot = FootText(ability);
            if (cooldown > 0.05f) foot = $"wait {cooldown:0.0}s";
            else if (activeSong) foot = "ACTIVE";
            _footLabels[i].Text = foot;
            _footLabels[i].AddThemeColorOverride("font_color", activeSong ? UiKit.Gold : cooldown > 0.05f ? UiKit.Bad : UiKit.Muted);
        }

        AbilityDef? cast = _engine.ActiveCast;
        bool showCast = _engine.IsCasting && cast != null;
        _castBar.Visible = showCast;
        if (showCast)
        {
            _castBar.Value = Math.Clamp(_engine.CastProgress01 * 100.0, 0.0, 100.0);
            string suffix = cast!.Kind == AbilityKind.Song ? "song" : "casting";
            _castLabel.Text = $"{cast.Name}  -  {suffix}  {_engine.CastProgress01 * 100f:0}%";
        }
        else
        {
            _castLabel.Text = "";
        }
    }

    private void OnBarGuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton mouse || !mouse.Pressed) return;
        if (mouse.ButtonIndex == MouseButton.WheelUp) { PreviousPage(); AcceptEvent(); }
        else if (mouse.ButtonIndex == MouseButton.WheelDown) { NextPage(); AcceptEvent(); }
    }

    private void AcceptEvent()
    {
        if (IsInsideTree()) GetViewport().SetInputAsHandled();
    }

    private static int SlotFromKey(InputEventKey key)
    {
        Key code = key.Keycode != Key.None ? key.Keycode : key.PhysicalKeycode;
        for (int i = 0; i < SlotKeys.Length; i++)
        {
            if (code == SlotKeys[i] || key.PhysicalKeycode == SlotKeys[i]) return i;
        }
        return -1;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!IsInsideTree()) return;
        if (@event is not InputEventKey key || !key.Pressed || key.Echo) return;
        if (GetViewport()?.GuiGetFocusOwner() is LineEdit or TextEdit) return;

        Key code = key.Keycode != Key.None ? key.Keycode : key.PhysicalKeycode;
        if (code == Key.Pageup || key.PhysicalKeycode == Key.Pageup)
        {
            PreviousPage();
            AcceptEvent();
            return;
        }
        if (code == Key.Pagedown || key.PhysicalKeycode == Key.Pagedown)
        {
            NextPage();
            AcceptEvent();
            return;
        }
        if (!HotkeysEnabled) return;
        if (key.CtrlPressed || key.AltPressed || key.MetaPressed) return;
        int slot = SlotFromKey(key);
        if (slot < 0) return;
        ActivateSlot(slot);
        AcceptEvent();
    }

    public override void _ExitTree()
    {
        if (_subscribed)
        {
            _engine.Message -= OnEngineMessage;
            _character.Changed -= OnCharacterChanged;
            _subscribed = false;
        }
    }
}
