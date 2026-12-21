using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Guild-hall spell/song scroll merchant window. Lists the class's level 21-50 scrolls that are usable at
/// the character's current level (auto-granted level 1-20 abilities are never sold) and teaches a scroll
/// through MerchantSpellCatalog.TryBuyScroll when bought.
///
/// Currency note: CharacterState has no coin field and CombatEngine.CoinsCopper has a private setter, so
/// this window cannot deduct from a wallet by itself. The lead can set PayCoins to a callback that checks
/// and spends the player's copper; when PayCoins is null the purchase succeeds (as TryBuyScroll documents
/// for UI testing). TotalSpentCopper tracks the prices paid through this window.
/// </summary>
public partial class SpellVendorUI : CanvasLayer
{
    private readonly CharacterState _character;
    private readonly CombatEngine _engine;
    private readonly List<AbilityDef> _items = new();

    private Control _root = null!;
    private Label _titleLabel = null!;
    private Label _subtitleLabel = null!;
    private Label _feedbackLabel = null!;
    private VBoxContainer _listBox = null!;
    private VBoxContainer _emptyBox = null!;
    private Label _emptyLabel = null!;

    private string _className = "";
    private string _merchantName = "";
    private string _feedback = "";
    private bool _isOpen;
    private int _totalSpentCopper;

    public IReadOnlyList<AbilityDef> Items => _items;
    public CombatEngine Engine => _engine;
    public bool IsOpen => _isOpen;
    public string ClassName => _className;
    public string MerchantName => _merchantName;
    public string FeedbackText => _feedback;
    public int LastPurchasePriceCopper { get; private set; }
    public int TotalSpentCopper => _totalSpentCopper;

    /// <summary>Optional wallet callback: receives the price in copper, returns true if the player can pay.
    /// When null, purchases use TryBuyScroll's default testing behavior (no coin deduction).</summary>
    public Func<int, bool>? PayCoins { get; set; }

    public event Action<string>? Message;
    public event Action<string>? ScrollPurchased;

    public SpellVendorUI(CharacterState character, CombatEngine engine)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        Name = "SpellVendorUI";
        Layer = 24;
        BuildUi();
        Visible = false;
        SetProcessUnhandledInput(false);
    }

    private static StyleBoxFlat RowStyle()
    {
        return new StyleBoxFlat
        {
            BgColor = new Color(0.065f, 0.082f, 0.11f, 0.92f),
            BorderColor = new Color(0.26f, 0.24f, 0.20f, 0.90f),
            BorderWidthLeft = 1,
            BorderWidthTop = 1,
            BorderWidthRight = 1,
            BorderWidthBottom = 1,
            CornerRadiusTopLeft = 6,
            CornerRadiusTopRight = 6,
            CornerRadiusBottomLeft = 6,
            CornerRadiusBottomRight = 6,
            ContentMarginLeft = 12,
            ContentMarginTop = 8,
            ContentMarginRight = 12,
            ContentMarginBottom = 8,
        };
    }

    private static StyleBoxFlat ButtonStyle(Color bg, Color border)
    {
        return new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = border,
            BorderWidthLeft = 1,
            BorderWidthTop = 1,
            BorderWidthRight = 1,
            BorderWidthBottom = 1,
            CornerRadiusTopLeft = 5,
            CornerRadiusTopRight = 5,
            CornerRadiusBottomLeft = 5,
            CornerRadiusBottomRight = 5,
            ContentMarginLeft = 10,
            ContentMarginTop = 5,
            ContentMarginRight = 10,
            ContentMarginBottom = 5,
        };
    }

    private static Button MakeButton(string text, int fontSize = 16)
    {
        var button = new Button
        {
            Text = text,
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop,
            CustomMinimumSize = new Vector2(120, 40),
        };
        button.AddThemeFontSizeOverride("font_size", fontSize);
        button.AddThemeColorOverride("font_color", UiKit.Text);
        button.AddThemeColorOverride("font_hover_color", UiKit.Gold);
        button.AddThemeColorOverride("font_pressed_color", UiKit.Gold);
        button.AddThemeColorOverride("font_disabled_color", UiKit.Muted);
        button.AddThemeStyleboxOverride("normal", ButtonStyle(new Color(0.11f, 0.14f, 0.19f, 0.96f), UiKit.PanelBorder));
        button.AddThemeStyleboxOverride("hover", ButtonStyle(new Color(0.17f, 0.19f, 0.23f, 0.98f), UiKit.Gold));
        button.AddThemeStyleboxOverride("pressed", ButtonStyle(new Color(0.22f, 0.19f, 0.12f, 0.98f), UiKit.Gold));
        button.AddThemeStyleboxOverride("disabled", ButtonStyle(new Color(0.07f, 0.08f, 0.10f, 0.85f), new Color(0.2f, 0.2f, 0.2f, 0.85f)));
        return button;
    }

    private void BuildUi()
    {
        _root = new Control { Name = "SpellVendorRoot", MouseFilter = Control.MouseFilterEnum.Stop };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var dim = new ColorRect { Color = new Color(0.01f, 0.014f, 0.02f, 0.72f), MouseFilter = Control.MouseFilterEnum.Stop };
        _root.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var panel = new PanelContainer { CustomMinimumSize = new Vector2(1320, 900), MouseFilter = Control.MouseFilterEnum.Stop };
        panel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.PanelBorder, 12, 2, 22));
        center.AddChild(panel);

        var column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 10);
        panel.AddChild(column);

        var header = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", 12);
        _titleLabel = UiKit.Label("Guild Spell Merchant", 34, UiKit.Gold);
        _subtitleLabel = UiKit.Label("", 17, UiKit.Muted, false);
        var close = MakeButton("Close", 16);
        close.CustomMinimumSize = new Vector2(110, 40);
        close.Pressed += Close;
        header.AddChild(_titleLabel);
        header.AddChild(UiKit.Spacer());
        header.AddChild(close);
        column.AddChild(header);
        column.AddChild(_subtitleLabel);

        var rule = new ColorRect { Color = new Color(0.38f, 0.33f, 0.25f, 0.65f), CustomMinimumSize = new Vector2(1, 2), MouseFilter = Control.MouseFilterEnum.Ignore };
        column.AddChild(rule);

        var scroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(1270, 700),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            MouseFilter = Control.MouseFilterEnum.Pass,
        };
        column.AddChild(scroll);

        _listBox = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _listBox.AddThemeConstantOverride("separation", 8);
        scroll.AddChild(_listBox);

        _emptyBox = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _emptyLabel = UiKit.Label("", 21, UiKit.Muted, false);
        _emptyLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _emptyLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _emptyLabel.CustomMinimumSize = new Vector2(1100, 0);
        _emptyBox.AddChild(_emptyLabel);
        _listBox.AddChild(_emptyBox);

        _feedbackLabel = UiKit.Label("", 17, UiKit.Gold, false);
        _feedbackLabel.HorizontalAlignment = HorizontalAlignment.Left;
        column.AddChild(_feedbackLabel);

        var hint = UiKit.Label("Level 1-20 spells and songs are learned automatically. Scrolls of level 21+ are sold here for your class.",
            14, UiKit.Muted, false);
        column.AddChild(hint);
    }

    public static string FormatCoins(int copper)
    {
        if (copper <= 0) return "0c";
        int plat = copper / 1000;
        copper %= 1000;
        int gold = copper / 100;
        copper %= 100;
        int silver = copper / 10;
        int cp = copper % 10;
        var parts = new List<string>(4);
        if (plat > 0) parts.Add($"{plat}p");
        if (gold > 0) parts.Add($"{gold}g");
        if (silver > 0) parts.Add($"{silver}s");
        if (cp > 0) parts.Add($"{cp}c");
        return parts.Count == 0 ? "0c" : string.Join(" ", parts);
    }

    private static string AbilityMetaLine(AbilityDef ability)
    {
        var parts = new List<string>();
        parts.Add(ability.ManaCost > 0f ? $"{ability.ManaCost:0} mana" : "no mana");
        parts.Add(ability.CastTimeSeconds > 0.001f ? $"{ability.CastTimeSeconds:0.#}s cast" : "instant");
        if (ability.School != MagicSchool.None) parts.Add(ability.School.ToString());
        if (ability.Kind == AbilityKind.Song && ability.InstrumentType != BardInstrument.None)
            parts.Add($"{ability.InstrumentType} instrument");
        if (ability.DurationSeconds > 0.001f) parts.Add($"{ability.DurationSeconds:0}s duration");
        return string.Join("  |  ", parts);
    }

    /// <summary>Opens the merchant window for a class (any spelling: Shadow Knight, SHADOWKNIGHT, ...).</summary>
    public void Open(string className, string merchantName)
    {
        _className = string.IsNullOrWhiteSpace(className)
            ? AbilityDatabase.NormalizeClass(_character.Class.ToString())
            : AbilityDatabase.NormalizeClass(className);
        if (string.IsNullOrWhiteSpace(_className)) _className = AbilityDatabase.NormalizeClass(_character.Class.ToString());
        _merchantName = string.IsNullOrWhiteSpace(merchantName) ? "Guild Merchant" : merchantName.Trim();
        _feedback = "";
        _isOpen = true;
        Visible = true;
        Refresh();
    }

    public void Close()
    {
        _isOpen = false;
        Visible = false;
        _feedback = "";
        if (_feedbackLabel != null) _feedbackLabel.Text = "";
    }

    private static string DisplayClass(string className)
    {
        return className switch
        {
            "SHADOWKNIGHT" => "Shadow Knight",
            "MAGICIAN" => "Magician",
            "NECROMANCER" => "Necromancer",
            "ENCHANTER" => "Enchanter",
            "PALADIN" => "Paladin",
            "WARRIOR" => "Warrior",
            "CLERIC" => "Cleric",
            "RANGER" => "Ranger",
            "DRUID" => "Druid",
            "MONK" => "Monk",
            "BARD" => "Bard",
            "ROGUE" => "Rogue",
            "SHAMAN" => "Shaman",
            "WIZARD" => "Wizard",
            _ => className,
        };
    }

    /// <summary>Reloads the list of scrolls available to this character at the current level.</summary>
    public void Refresh()
    {
        _items.Clear();
        if (!string.IsNullOrEmpty(_className))
        {
            foreach (AbilityDef ability in MerchantSpellCatalog.GetScrollsForSale(_className, _character.Level))
                _items.Add(ability);
        }

        _titleLabel.Text = $"{_merchantName}  -  {DisplayClass(_className)} Scrolls";
        _subtitleLabel.Text = $"{_character.Name}, Level {_character.Level} {DisplayClass(_character.Class.ToString())}  |  Guild Hall scroll merchant";
        _feedbackLabel.Text = _feedback;

        foreach (Node child in _listBox.GetChildren())
        {
            _listBox.RemoveChild(child);
            child.QueueFree();
        }
        _emptyBox = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _emptyLabel = UiKit.Label("", 21, UiKit.Muted, false);
        _emptyLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _emptyLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _emptyLabel.CustomMinimumSize = new Vector2(1100, 0);
        _emptyBox.AddChild(_emptyLabel);

        if (_items.Count == 0)
        {
            bool anyVendorSpells = AbilityDatabase.GetVendorSpells(_className, MerchantSpellCatalog.VendorMinLevelExclusive, ClassicLeveling.MaxLevel).Count > 0;
            if (!anyVendorSpells)
                _emptyLabel.Text = $"{DisplayClass(_className)} abilities are all learned automatically as you level. There are no level 21+ scrolls for sale.";
            else if (_character.Level <= MerchantSpellCatalog.VendorMinLevelExclusive)
                _emptyLabel.Text = $"Guild merchants sell level {MerchantSpellCatalog.VendorMinLevelExclusive + 1}+ scrolls for {DisplayClass(_className)}. Reach level {MerchantSpellCatalog.VendorMinLevelExclusive + 1} to buy them.";
            else
                _emptyLabel.Text = $"No new {DisplayClass(_className)} scrolls are for sale at level {_character.Level} yet.";
            _emptyBox.Visible = true;
            _listBox.AddChild(_emptyBox);
            return;
        }

        for (int i = 0; i < _items.Count; i++)
            _listBox.AddChild(BuildRow(i, _items[i]));
    }

    private Control BuildRow(int index, AbilityDef ability)
    {
        bool known = _character.KnowsAbility(ability.Id);
        bool levelOk = _character.Level >= ability.Level;
        int price = MerchantSpellCatalog.GetScrollPriceCopper(ability);

        var row = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Pass, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeStyleboxOverride("panel", RowStyle());

        var line = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        line.AddThemeConstantOverride("separation", 14);
        row.AddChild(line);

        var levelLabel = UiKit.Label($"L {ability.Level}", 18, UiKit.Gold);
        levelLabel.CustomMinimumSize = new Vector2(52, 0);
        levelLabel.VerticalAlignment = VerticalAlignment.Center;
        line.AddChild(levelLabel);

        string kindText = ability.Kind switch { AbilityKind.Song => "SONG", AbilityKind.Spell => "SPELL", AbilityKind.Ability => "ABILITY", _ => "SCROLL" };
        Color kindColor = ability.Kind == AbilityKind.Song ? new Color(0.78f, 0.62f, 0.95f, 1f) : kindText == "SPELL" ? UiKit.Accent : UiKit.Gold;
        var kindLabel = UiKit.Label(kindText, 13, kindColor, false);
        kindLabel.CustomMinimumSize = new Vector2(72, 0);
        kindLabel.VerticalAlignment = VerticalAlignment.Center;
        line.AddChild(kindLabel);

        var middle = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        middle.AddThemeConstantOverride("separation", 1);
        var nameLabel = UiKit.Label(ability.Name, 22, known ? UiKit.Muted : UiKit.Text);
        middle.AddChild(nameLabel);
        var desc = UiKit.Label(ability.Description, 15, UiKit.Muted, false);
        desc.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        desc.CustomMinimumSize = new Vector2(740, 0);
        middle.AddChild(desc);
        middle.AddChild(UiKit.Label(AbilityMetaLine(ability), 13, new Color(0.55f, 0.62f, 0.70f, 1f), false));
        line.AddChild(middle);

        var right = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, CustomMinimumSize = new Vector2(170, 0) };
        right.AddThemeConstantOverride("separation", 4);
        var priceLabel = UiKit.Label(FormatCoins(price), 18, UiKit.Gold);
        priceLabel.HorizontalAlignment = HorizontalAlignment.Center;
        right.AddChild(priceLabel);

        string buttonText = known ? "Known" : !levelOk ? $"Requires L{ability.Level}" : "Buy Scroll";
        Button buy = MakeButton(buttonText, 15);
        buy.CustomMinimumSize = new Vector2(160, 38);
        buy.Disabled = known || !levelOk;
        buy.TooltipText = known
            ? $"{ability.Name} is already known."
            : !levelOk
                ? $"You must be level {ability.Level} to use this scroll."
                : $"Buy the scroll of {ability.Name} for {FormatCoins(price)}.";
        int rowIndex = index;
        buy.Pressed += () => Buy(rowIndex);
        right.AddChild(buy);
        line.AddChild(right);

        return row;
    }

    /// <summary>Buys the scroll at index from the current list. Returns true when the scroll was learned.</summary>
    public bool Buy(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            SetFeedback("That scroll is not for sale.");
            return false;
        }
        AbilityDef ability = _items[index];
        if (_character.KnowsAbility(ability.Id))
        {
            SetFeedback($"{ability.Name} is already known.");
            return false;
        }
        if (ability.Level > _character.Level)
        {
            SetFeedback($"You must reach level {ability.Level} to use {ability.Name}.");
            return false;
        }

        Func<int, bool>? wallet = PayCoins;
        bool bought = MerchantSpellCatalog.TryBuyScroll(_character, ability.Id, out int price, wallet);
        if (!bought)
        {
            SetFeedback(wallet != null
                ? $"You cannot afford {ability.Name} ({FormatCoins(MerchantSpellCatalog.GetScrollPriceCopper(ability))})."
                : $"You cannot buy {ability.Name} right now.");
            return false;
        }

        LastPurchasePriceCopper = price;
        _totalSpentCopper += price;
        _feedback = $"You purchased the scroll of {ability.Name} for {FormatCoins(price)}. It is now on your action bar.";
        Refresh();
        Message?.Invoke(_feedback);
        ScrollPurchased?.Invoke(ability.Id);
        return true;
    }

    private void SetFeedback(string text)
    {
        _feedback = text ?? "";
        if (_feedbackLabel != null) _feedbackLabel.Text = _feedback;
    }

    /// <summary>True when the class has vendor scrolls at any level 21-50.</summary>
    public static bool ClassHasVendorScrolls(string className)
        => AbilityDatabase.GetVendorSpells(AbilityDatabase.NormalizeClass(className), MerchantSpellCatalog.VendorMinLevelExclusive, ClassicLeveling.MaxLevel).Count > 0;
}
