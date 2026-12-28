using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Guild-hall spell/song scroll merchant window. Lists the scrolls of a class up to a few levels above the character's.
/// What is bought goes to the inventory, and the window that a right-click opens there scribes a scroll. OpenShop adds a merchant's
/// researched stock. Every merchant buys (SpellVendorUI.Sell.cs).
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
    private readonly List<Offer> _goods = new();
    private IReadOnlyList<Offer> _stock = [];
    private int _greed;
    private FactionCon _regard = FactionCon.Indifferent;
    private bool _guild;

    private Control _root = null!;
    private Label _titleLabel = null!;
    private Label _subtitleLabel = null!;
    private Label _feedbackLabel = null!;
    private Label _hintLabel = null!;
    private ScrollContainer _scroll = null!;
    private VBoxContainer _listBox = null!;
    private VBoxContainer _emptyBox = null!;
    private Label _emptyLabel = null!;

    private string _className = "";
    private string _merchantName = "";
    private string _feedback = "";
    private bool _isOpen;
    private int _totalSpentCopper;

    public IReadOnlyList<AbilityDef> Items => _items;
    /// <summary>The researched stock, without the scrolls listed in Items.</summary>
    internal IReadOnlyList<Offer> Goods => _goods;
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
    internal event Action<string, int>? ItemPurchased;
    /// <summary>Asks for goods that there are only so many of, and says how many the buyer gets. On a server that takes a moment.</summary>
    internal Action<Offer, int, Action<int>>? Reserve { get; set; }
    /// <summary>The merchant got something: item, how many, and its spent charges.</summary>
    internal event Action<string, int, int>? Stocked;
    internal event Action? Closed;
    private bool _waiting;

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

    // The looks of the dialog window.
    private static StyleBoxFlat Look(string fill, string edge, int sides, int ends)
    {
        var style = Folio.Style(fill, edge, 6, 1);
        (style.ContentMarginLeft, style.ContentMarginRight, style.ContentMarginTop, style.ContentMarginBottom) = (sides, sides, ends, ends);
        return style;
    }

    private static StyleBoxFlat RowStyle() => Look("ffffff0a", "7a603555", 14, 8);

    private static Button MakeButton(string text, int fontSize = 16)
    {
        var button = new Button
        {
            Text = text,
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            CustomMinimumSize = new Vector2(120, 40),
        };
        button.AddThemeFontSizeOverride("font_size", fontSize);
        button.AddThemeColorOverride("font_hover_color", new Color(Folio.Gold));
        button.AddThemeColorOverride("font_pressed_color", new Color(Folio.Gold));
        button.AddThemeColorOverride("font_disabled_color", UiKit.Muted);
        button.AddThemeStyleboxOverride("hover", Look("4a371999", Folio.Gold, 10, 5));
        button.AddThemeStyleboxOverride("pressed", Look("6b4f22cc", Folio.Gold, 10, 5));
        button.AddThemeStyleboxOverride("disabled", Look("00000033", "7a603533", 10, 5));
        Choose(button, false);
        return button;
    }

    private static void Choose(Button button, bool on)
    {
        button.AddThemeStyleboxOverride("normal", on ? Look("4a371999", "b98f48", 10, 5) : Look("ffffff14", "7a603588", 10, 5));
        button.AddThemeColorOverride("font_color", on ? new Color(Folio.Gold) : UiKit.Text);
    }

    private void BuildUi()
    {
        _root=Folio.Root(this,"SpellVendorRoot");
        var panel = Folio.At(_root, new Control(), 0, 0, 1320, 900);
        var glass = new Panel { MouseFilter = Control.MouseFilterEnum.Ignore };
        glass.AddThemeStyleboxOverride("panel", MenuStyles.Glass());
        panel.AddChild(glass);
        glass.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        MenuStyles.Shine(panel, 150);

        var column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 10);
        Folio.At(panel, column, 26, 18, 1268, 864);
        _ = new FloatingPanel(_root,panel,"vendor",.72f,new(.24f,.4f));

        var header = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", 12);
        _titleLabel = UiKit.Label("Guild Spell Merchant", 34, new Color(Folio.Gold));
        _titleLabel.AddThemeFontOverride("font", CourtTheme.Serif());
        _subtitleLabel = UiKit.Label("", 17, UiKit.Muted, false);
        var close = MakeButton("Close", 16);
        close.CustomMinimumSize = new Vector2(110, 40);
        close.Pressed += Close;
        header.AddChild(_titleLabel);
        header.AddChild(UiKit.Spacer());
        _buyTab = MakeButton("Buy", 18);
        _buyTab.Pressed += () => ShowTab(false);
        _sellTab = MakeButton("Sell", 18);
        _sellTab.Pressed += () => ShowTab(true);
        header.AddChild(_buyTab);
        header.AddChild(_sellTab);
        header.AddChild(close);
        column.AddChild(header);
        column.AddChild(_subtitleLabel);

        var rule = new ColorRect { Color = new Color("4a403288"), CustomMinimumSize = new Vector2(1, 2), MouseFilter = Control.MouseFilterEnum.Ignore };
        column.AddChild(rule);

        var scroll = _scroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(1268, 660),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            MouseFilter = Control.MouseFilterEnum.Pass,
        };
        var bar = scroll.GetVScrollBar();
        bar.CustomMinimumSize = new Vector2(10, 0);
        bar.AddThemeStyleboxOverride("grabber", Folio.Style("806435", "806435", 5));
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

        _hintLabel = UiKit.Label("", 14, UiKit.Muted, false);
        column.AddChild(_hintLabel);
    }

    public static string FormatCoins(int copper) => CampCheck.Game.Items.Currency.Format(copper);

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
    public void Open(string className, string merchantName) => Show(className, merchantName, [], 0, true);

    /// <summary>Opens a merchant with its own stock. A guild's seller also has the scrolls of that class.</summary>
    internal void OpenShop(string className, string merchantName, IReadOnlyList<Offer> stock, int greed, FactionCon regard = FactionCon.Indifferent)
    {
        _regard = regard;
        Show(className, merchantName, stock, greed, !string.IsNullOrWhiteSpace(className));
    }

    /// <summary>The shelf has changed while the window is open.</summary>
    internal void Restock(IReadOnlyList<Offer> stock)
    {
        _stock = stock;
        if (_isOpen) Refresh();
    }

    private void Show(string className, string merchantName, IReadOnlyList<Offer> stock, int greed, bool guild)
    {
        _waiting = false;
        (_stock, _greed, _guild) = (stock, greed, guild);
        _className = string.IsNullOrWhiteSpace(className)
            ? AbilityDatabase.NormalizeClass(_character.Class.ToString())
            : AbilityDatabase.NormalizeClass(className);
        if (string.IsNullOrWhiteSpace(_className)) _className = AbilityDatabase.NormalizeClass(_character.Class.ToString());
        _merchantName = string.IsNullOrWhiteSpace(merchantName) ? "Guild Merchant" : merchantName.Trim();
        _feedback = "";
        // Someone without wares still buys.
        _selling = _stock.Count == 0 && !(guild && ClassHasVendorScrolls(_className));
        _isOpen = true;
        Visible = true;
        Refresh();
        _scroll.ScrollVertical = 0;
    }

    public void Close()
    {
        if (_isOpen) Closed?.Invoke();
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
            "BEASTLORD" => "Beastlord",
            _ => className,
        };
    }

    /// <summary>Reloads the list of scrolls available to this character at the current level.</summary>
    public void Refresh()
    {
        _items.Clear();
        _goods.Clear();
        if (_guild && !string.IsNullOrEmpty(_className))
        {
            foreach (AbilityDef ability in MerchantSpellCatalog.GetScrollsForSale(_className, _character.Level + LevelsAhead))
                _items.Add(ability);
        }
        foreach (Offer offer in _stock)
        {
            if (offer.IsSecondHand || Lesson(offer) is not { } lesson) _goods.Add(offer);
            else if (!_items.Contains(lesson)) _items.Add(lesson);
        }
        // What the buyer can scribe now, then what comes next, then what is known already.
        int Rank(AbilityDef a) => _character.HasLearned(a.Id) || Holds(a) ? 2 : a.Level > _character.Level ? 1 : 0;
        _items.Sort((a, b) => Rank(a) != Rank(b) ? Rank(a).CompareTo(Rank(b)) : a.Level != b.Level ? a.Level.CompareTo(b.Level) : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
        // Goods first, then what players sold, then scrolls that teach the buyer nothing.
        var ordered = _goods.OrderBy(o => o.IsScroll && !o.IsSecondHand).ThenBy(o => o.IsSecondHand).ThenBy(o => o.IsScroll && o.Teaches.Count == 0).ToList();
        _goods.Clear();
        _goods.AddRange(ordered);

        ListWares();
        Choose(_buyTab, !_selling);
        Choose(_sellTab, _selling);

        _titleLabel.Text = _guild ? $"{_merchantName}  -  {DisplayClass(_className)} Scrolls" : _merchantName;
        _subtitleLabel.Text = $"{_character.Name}, Level {_character.Level} {DisplayClass(_character.Class.ToString())}  |  You have {FormatCoins(_engine.CoinsCopper)}";
        _hintLabel.Text = _selling ? "Merchants pay less than an item is worth. Charisma and their regard for you raise the price." : _guild || _stock.Any(o => o.IsScroll)
            ? "Right-click a scroll in your bags and press Scribe to learn its spell." : "Charisma lowers prices.";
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

        if (_selling)
        {
            for (int i = 0; i < _wares.Count; i++) _listBox.AddChild(BuildWareRow(i, _wares[i]));
            if (_wares.Count > 0) return;
            _emptyLabel.Text = "You carry nothing to sell.";
            _listBox.AddChild(_emptyBox);
            return;
        }

        if (_items.Count == 0 && _goods.Count == 0)
        {
            bool anyVendorSpells = AbilityDatabase.GetVendorSpells(_className, 0, ClassicLeveling.MaxLevel).Count > 0;
            if (!_guild)
                _emptyLabel.Text = $"{_merchantName} has nothing to sell.";
            else if (!anyVendorSpells)
                _emptyLabel.Text = $"{DisplayClass(_className)} abilities come with your level and your training. There are no scrolls for them.";
            else
                _emptyLabel.Text = $"No new {DisplayClass(_className)} scrolls are for sale at level {_character.Level} yet.";
            _emptyBox.Visible = true;
            _listBox.AddChild(_emptyBox);
            return;
        }

        for (int i = 0; i < _items.Count; i++)
            _listBox.AddChild(BuildRow(i, _items[i]));
        for (int i = 0; i < _goods.Count; i++)
            _listBox.AddChild(BuildGoodsRow(i, _goods[i]));
    }

    private double Markup => MerchantStock.Markup(_character.GetStat(StatId.Charisma), _greed, _regard);
    private int Asking(AbilityDef ability) => MerchantStock.Asking(MerchantSpellCatalog.GetScrollPriceCopper(ability), Markup);
    internal int Asking(Offer offer) => MerchantStock.Asking(offer.Price, Markup);

    /// <summary>How far above the buyer's level a guild merchant shows scrolls.</summary>
    private const int LevelsAhead = 4;
    private bool Holds(AbilityDef ability) => _character.Inventory.AllIds().Contains(Scrolls.For(ability).Id);

    /// <summary>The ability this scroll would teach the buyer.</summary>
    private AbilityDef? Lesson(Offer offer)
    {
        string own = AbilityDatabase.NormalizeClass(_character.Class.ToString());
        return offer.Teaches.FirstOrDefault(a => a.ClassName == own);
    }

    /// <summary>Why a scroll among the goods cannot be bought, or null for everything that can.</summary>
    private string? Refusal(Offer offer)
    {
        if (!offer.IsScroll || offer.IsSecondHand) return _character.Inventory.Refuses(offer.Item.Id) ? "You have one" : null;
        // Scrolls of other classes are for friends and other characters.
        return offer.Teaches.Count == 0 ? "Not in the game yet" : null;
    }

    private static string GoodsLine(ItemDef item)
    {
        var parts = new List<string> { item.ItemType };
        if (item.WeaponDamage > 0) parts.Add(item.WeaponDelay > 0 ? $"{item.WeaponDamage} damage / {item.WeaponDelay} delay" : $"{item.WeaponDamage} damage");
        if (item.BagSlots > 0) parts.Add($"{item.BagSlots} slots");
        parts.AddRange(item.Stats.Where(s => s.Value != 0).Select(s => $"{s.Key} {s.Value:+0;-0}"));
        if (item.AllowedClasses.Count > 0) parts.Add(string.Join(", ", item.AllowedClasses.Select(DisplayClass)));
        return string.Join("  |  ", parts);
    }

    private Control BuildGoodsRow(int index, Offer offer)
    {
        string? refusal = Refusal(offer);
        string few = offer.Left is not { } left ? "" : offer.IsSecondHand ? Spent(offer) : $"{left} left";
        string detail = offer.IsScroll && offer.Teaches.Count > 0
            ? string.Join(", ", offer.Teaches.Select(a => $"{DisplayClass(a.ClassName)} {a.Level}")) : GoodsLine(offer.Item);
        return BuildItemRow(offer.Item, new InventoryItem { Id = offer.Item.Id, Used = offer.Used }, offer.Left ?? 1, [detail, offer.IsScroll ? "" : offer.Item.Description, few], Asking(offer), "Buy", refusal,
            Math.Min(offer.Item.StackLimit, offer.Left ?? int.MaxValue), count => BuyGoods(index, count));
    }

    private static string Spent(Offer offer)
        => offer.Used > 0 && offer.Item.ChargesLeft(offer.Used) is >= 0 and var charges ? $"Sold by a player, {charges} charges left" : "Sold by a player";

    /// <summary>An item with its price and a button for one, and for a stack when it has more than one.</summary>
    private Control BuildItemRow(ItemDef item, InventoryItem shown, int held, string[] details, int price, string verb, string? refusal, int stack, Action<int> trade)
    {
        var row = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Pass, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeStyleboxOverride("panel", RowStyle());
        HoverCard.Attach(row, () => ItemCards.For(_character, item, shown));
        var line = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        line.AddThemeConstantOverride("separation", 14);
        row.AddChild(line);

        var (symbol, tone) = CharacterSheetUI.ItemSymbol(item);
        var icon = Folio.Icon(line, symbol, 0, 0, 56, tone);
        icon.CustomMinimumSize = new Vector2(56, 56);
        icon.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        new StackBadge(icon, 56).Count(held);

        var middle = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        middle.AddThemeConstantOverride("separation", 1);
        middle.AddChild(UiKit.Label(item.Name, 22, refusal == null ? UiKit.Text : UiKit.Muted));
        foreach (string text in details)
        {
            if (string.IsNullOrWhiteSpace(text)) continue;
            var label = UiKit.Label(text, 15, UiKit.Muted, false);
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            label.CustomMinimumSize = new Vector2(740, 0);
            middle.AddChild(label);
        }
        line.AddChild(middle);

        var right = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, CustomMinimumSize = new Vector2(250, 0) };
        right.AddThemeConstantOverride("separation", 4);
        var priceLabel = UiKit.Label(FormatCoins(price), 18, UiKit.Gold);
        priceLabel.HorizontalAlignment = HorizontalAlignment.Center;
        right.AddChild(priceLabel);
        var buttons = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        buttons.AddThemeConstantOverride("separation", 8);
        right.AddChild(buttons);
        foreach (int count in stack > 1 && refusal == null ? new[] { 1, stack } : new[] { 1 })
        {
            Button buy = MakeButton(refusal ?? (count > 1 ? $"{verb} {count}" : verb), 15);
            buy.CustomMinimumSize = new Vector2(refusal == null ? 110 : 190, 38);
            buy.Disabled = refusal != null;
            if (refusal == null) buy.TooltipText = $"{verb} {count} for {FormatCoins((int)Math.Min(int.MaxValue, (long)price * count))}.";
            buy.Pressed += () => trade(count);
            buttons.AddChild(buy);
        }
        line.AddChild(right);
        return row;
    }

    /// <summary>Buys from the goods list. Only what fits in the inventory is paid for.</summary>
    internal bool BuyGoods(int index, int count = 1)
    {
        if (index < 0 || index >= _goods.Count || count < 1 || Refusal(_goods[index]) != null)
        {
            SetFeedback("That is not for sale.");
            return false;
        }
        Offer offer = _goods[index];
        int price = Asking(offer);
        if ((long)price * count > _engine.CoinsCopper)
        {
            SetFeedback($"You cannot afford {(count > 1 ? count + " " : "")}{offer.Item.Name} ({FormatCoins((int)Math.Min(int.MaxValue, (long)price * count))}).");
            return false;
        }
        if (offer.Left == null) return Deliver(offer, count, count);
        if (Reserve == null || _waiting) return false;
        _waiting = true;
        bool done = false;
        Reserve(offer, Math.Min(count, offer.Left.Value), got =>
        {
            _waiting = false;
            if (got > 0) done = Deliver(offer, count, got);
            else SetFeedback($"{offer.Item.Name} has just been sold.");
        });
        return done || _waiting;
    }

    /// <summary>Hands over what there is, and takes the coin for what fits in the bags.</summary>
    private bool Deliver(Offer offer, int count, int there)
    {
        int price = Asking(offer), bought = (int)Math.Min(there, _engine.CoinsCopper / price);
        bought -= _character.Inventory.Gain(offer.Item.Id, bought, offer.Used);
        // The rest goes back on the shelf.
        if (offer.Left != null && bought < there) Stocked?.Invoke(offer.Item.Id, there - bought, offer.Used);
        if (bought <= 0)
        {
            SetFeedback(_character.Inventory.NoRoomFor(offer.Item.Id));
            return false;
        }
        LastPurchasePriceCopper = price * bought;
        _engine.TrySpendCoins(LastPurchasePriceCopper);
        _totalSpentCopper += LastPurchasePriceCopper;
        _feedback = $"You bought {offer.Item.Name}{(bought > 1 ? $" x{bought}" : "")} for {FormatCoins(LastPurchasePriceCopper)}." +
            (bought < there ? " The rest did not fit." : bought < count ? " There were no more." : "");
        Refresh();
        Message?.Invoke(_feedback);
        ItemPurchased?.Invoke(offer.Item.Id, bought);
        return true;
    }

    private Control BuildRow(int index, AbilityDef ability)
    {
        bool known = _character.HasLearned(ability.Id);
        bool levelOk = _character.Level >= ability.Level;
        int price = Asking(ability);

        var row = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Pass, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeStyleboxOverride("panel", RowStyle());
        HoverCard.Attach(row, () => AbilityCards.For(_character, ability));

        var line = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        line.AddThemeConstantOverride("separation", 14);
        row.AddChild(line);

        var levelLabel = UiKit.Label($"L {ability.Level}", 18, UiKit.Gold);
        levelLabel.CustomMinimumSize = new Vector2(52, 0);
        levelLabel.VerticalAlignment = VerticalAlignment.Center;
        line.AddChild(levelLabel);

        var (symbol, tone) = SpellBookUI.Symbol(ability);
        var icon = Folio.Icon(line, symbol, 0, 0, 56, tone);
        icon.CustomMinimumSize = new Vector2(56, 56);
        icon.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;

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

        string buttonText = known ? "Known" : Holds(ability) ? "In your bags" : "Buy Scroll";
        Button buy = MakeButton(buttonText, 15);
        buy.CustomMinimumSize = new Vector2(160, 38);
        buy.Disabled = known || Holds(ability);
        buy.TooltipText = known
            ? $"{ability.Name} is already known."
            : !levelOk
                ? $"Buy it now and scribe it at level {ability.Level}."
                : $"Buy the scroll of {ability.Name} for {FormatCoins(price)}.";
        int rowIndex = index;
        buy.Pressed += () => Buy(rowIndex);
        right.AddChild(buy);
        line.AddChild(right);

        return row;
    }

    /// <summary>Buys the scroll at index from the current list. Returns true when it is in the bags.</summary>
    public bool Buy(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            SetFeedback("That scroll is not for sale.");
            return false;
        }
        AbilityDef ability = _items[index];
        if (_character.HasLearned(ability.Id))
        {
            SetFeedback($"{ability.Name} is already known.");
            return false;
        }
        string scroll = Scrolls.For(ability).Id;
        if (!_character.Inventory.HasRoom(scroll))
        {
            SetFeedback(_character.Inventory.NoRoomFor(scroll));
            return false;
        }

        Func<int, bool>? wallet = PayCoins;
        bool bought = MerchantSpellCatalog.TryBuyScroll(_character, ability.Id, out int price, wallet, Markup);
        if (!bought)
        {
            SetFeedback(wallet != null
                ? $"You cannot afford {ability.Name} ({FormatCoins(Asking(ability))})."
                : $"You cannot buy {ability.Name} right now.");
            return false;
        }

        LastPurchasePriceCopper = price;
        _totalSpentCopper += price;
        _feedback = $"You purchased the scroll of {ability.Name} for {FormatCoins(price)}. Right-click it in your bags and press Scribe.";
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

    /// <summary>True when the class has any scrolls at all.</summary>
    public static bool ClassHasVendorScrolls(string className)
        => AbilityDatabase.GetVendorSpells(AbilityDatabase.NormalizeClass(className), 0, ClassicLeveling.MaxLevel).Count > 0;
}
