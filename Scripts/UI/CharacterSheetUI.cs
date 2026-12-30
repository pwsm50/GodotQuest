using static CampCheck.UI.Folio;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Classic-style character sheet (E key, wired by the game): all attributes and derived stats with
/// modifier highlighting and source tooltips, inventory, and a rotating character doll surrounded
/// by the 21 equipment slots. Built entirely in code so it works without theme assets.
/// </summary>
public partial class CharacterSheetUI : CanvasLayer
{
    private static readonly EquipSlot[] LeftSlots =
    {
        EquipSlot.Head, EquipSlot.Shoulders, EquipSlot.Back, EquipSlot.Chest,
        EquipSlot.Arms, EquipSlot.Hands, EquipSlot.Waist, EquipSlot.Legs, EquipSlot.Feet,
    };

    private static readonly EquipSlot[] RightSlots =
    {
        EquipSlot.Face, EquipSlot.Ear1, EquipSlot.Ear2, EquipSlot.Neck,
        EquipSlot.Wrist1, EquipSlot.Wrist2, EquipSlot.Finger1, EquipSlot.Finger2,
    };

    private static readonly EquipSlot[] LowerSlots =
    {
        EquipSlot.MainHand, EquipSlot.OffHand, EquipSlot.Range, EquipSlot.Ammo,
    };

    private static readonly EquipSlot[] AllSlots = LeftSlots.Concat(RightSlots).Concat(LowerSlots).ToArray();

    private static readonly Color ModifierGold = new(1.0f, 0.84f, 0.38f, 1f);
    private static readonly Color PanelInset = new(0.03f, 0.045f, 0.065f, 0.72f);
    private static readonly Color PanelInsetBorder = new(0.20f, 0.23f, 0.27f, 0.9f);

    private const int Wide = 1840, High = 1396;
    private readonly CharacterState _character;
    private readonly string? _assetsRoot;
    private readonly Control _root;
    private readonly CharacterDollView _doll;
    private readonly Label _identity;
    private readonly string _city;
    private readonly Button _close;
    private readonly Button[] _windows;
    private readonly Button _keys;
    private readonly Dictionary<EquipSlot, Button> _gear = new();
    private readonly Dictionary<EquipSlot, (string? Id, TextureRect Icon)> _worn = new();
    private readonly Dictionary<EquipSlot, StackBadge> _wornCounts = new();
    private readonly Dictionary<string, (Control row, Label value, Label bonus)> _values = new();
    private int _wornIcons;
    private bool _open;
    private double _refreshAccum;
    public bool IsOpen => _open;
    public int EquipmentSlotCount => _gear.Count;
    public int DisplayedAttributeCount => _character.GetAttributeLines().Count;
    public CharacterDollView Doll => _doll;
    public string LookCaption => $"{_character.EquippedItemIds.Count} of {AllSlots.Length} slots equipped";
    public CharacterState Character => _character;

    private static (string, int) Symbol(EquipSlot slot)
    {
        string name = slot.ToString().TrimEnd('1', '2');
        return (name, name switch { "MainHand" or "OffHand" or "Range" => 1, "Neck" or "Finger" => 4, "Ear" or "Face" => 3, _ => 2 });
    }

    /// <summary>What an empty slot shows: a grey item, or the drawn symbol without EverQuest's icons, and the slot's name in the middle.</summary>
    internal static TextureRect EmptySlot(Control parent, EquipSlot slot, int x, int y, int size)
    {
        var (name, tone) = Symbol(slot);
        string? picture = GameIcons.Slot(name);
        var icon = Icon(parent, picture ?? name, x, y, size, picture == null ? tone : 0);
        // The drawn symbols are bright, so they are dimmed once more than the grey items.
        if (picture == null) icon.SelfModulate = Dim;
        var label = Txt(icon, ItemDatabase.SlotDisplayName(slot).Replace(' ', '\n'), 0, 0, size, size, slot == EquipSlot.Shoulders ? 17 : 23, White, align: Center, bold: true);
        label.AddThemeColorOverride("font_outline_color", new Color("14181d"));
        label.AddThemeConstantOverride("outline_size", 9);
        label.AddThemeConstantOverride("line_spacing", -4);
        return icon;
    }
    private static readonly Color Faint = new(1, 1, 1, .26f);
    /// <summary>Half opacity for everything in an empty slot.</summary>
    internal static readonly Color Dim = new(1, 1, 1, .5f);

    /// <summary>Empty slots are dim, except those that the item under the pointer can go to.</summary>
    private void ShadeSlots()
    {
        var held = _carried ?? (GetViewport()?.GuiIsDragging() == true ? ItemDrag.Held : null);
        var moved = held == null ? null : ItemDatabase.Get(held.Id);
        foreach (var (slot, b) in _gear)
        {
            var shade = _character.GetEquippedItem(slot) != null ? _carriedGear == slot ? Faint : Colors.White
                : moved != null && Fits(held!, slot) && _character.CannotEquip(moved, slot) == null ? Colors.White : Dim;
            if (b.Modulate != shade) b.Modulate = shade;
        }
    }

    internal Control RowForTest(string key) => _values[key].row;
    internal string BonusForTest(string key) => _values[key].bonus.Text;
    internal Label IdentityForTest => _identity;
    internal IReadOnlyList<Button> WindowButtonsForTest => _windows;
    internal Button CloseForTest => _close;
    internal Button KeyringForTest => _keys;
    /// <summary>EverQuest's picture of an ordinary key, or the drawn one without its icons.</summary>
    internal static string KeyPicture => ItemSymbol(ItemDatabase.Get(DroppedItems.IdOf(20600))!).Item1;
    internal IEnumerable<string> RowKeysForTest => _values.Keys;
    internal IEnumerable<Control> RowsForTest => _values.Values.Select(v => v.row);

    public CharacterSheetUI(CharacterState character, string? assetsRoot = null)
    {
        _character = character;
        _assetsRoot = assetsRoot;
        Name = "CharacterSheet";
        Layer = 20;
        _root = Root(this, "CharacterSheetRoot");
        _city = StartLocationResolver.Get(character.Draft).CityName;
        // The figure and the slots say what this window is, so it has no title. The player moves it by any empty part.
        var p = Box(_root, 0, 0, Wide, High, "101219", "433a2c", 28);
        _ = new FloatingPanel(_root, p, "CharacterSheetRoot", .55f, new Vector2(.04f, .36f));
        Corners(p, Wide, High);
        Txt(p, character.Name, 184, 42, 572, 60, 40, Gold, true, Center);
        _identity = Txt(p, "", 184, 100, 572, 72, 22, Muted, align: Center);
        Box(p, 194, 366, 552, 552, "0a0d13", "29231c", 276);
        _doll = new CharacterDollView { CustomMinimumSize = Vector2.Zero };
        _doll.SetAutoRotate(false);
        At(p, _doll, 180, 186, 580, 926);
        // Both columns end level with the panel of numbers beside them.
        for (int i = 0; i < LeftSlots.Length; i++)
            AddSlot(LeftSlots[i], 58, 48 + i * 1114 / (LeftSlots.Length - 1));
        for (int i = 0; i < RightSlots.Length; i++)
            AddSlot(RightSlots[i], 774, 48 + i * 1114 / (RightSlots.Length - 1));
        for (int i = 0; i < LowerSlots.Length; i++)
            AddSlot(LowerSlots[i], 200 + i * 144, 1162);

        void AddSlot(EquipSlot slot, int x, int y)
        {
            var b = _gear[slot] = Btn(p, "", x, y, 108, 108, () => { });
            _worn[slot] = (null, EmptySlot(b, slot, 0, 0, 108));
            _wornCounts[slot] = new StackBadge(b, 108);
            HoverCard.Attach(b, () =>
            {
                if (IsCarrying || _character.GetEquippedItem(slot) is not { } item) return [];
                var cards = ItemCards.For(_character, item, new InventoryItem { Id = item.Id, Count = _character.EquippedCount(slot), Used = _character.EquippedUsed(slot) }, compare: false);
                cards[0].Sight = cards[0].Sight! with { Mine = true, Worn = slot };
                return cards;
            });
            if (slot == EquipSlot.Head) AddHelmetLight(p, x + 108, y + 54);
            BindGear(b, slot);
        }
        Box(p, 930, 48, 856, 1222);
        // The second heading leaves room for the button that closes the window.
        Section(p, "Vitals", 964, 68, 374); Section(p, "Resists", 1378, 68, 300);
        Section(p, "Attributes", 964, 364, 374);
        const int step = 58, defense = 422;
        Section(p, "Defense", 1378, defense, 374);
        BuildInventory(p);
        var lines = character.GetAttributeLines();
        void Column(int x, int y, string[] keys, int step = 58)
        {
            foreach (string key in keys)
            {
                var row = At(p, new Control(), x, y, 374, step - 4);
                string label = key switch { "FOOD" => "Food", "DRINK" => "Drink", _ => lines.First(l => l.Key == key).Label.Replace(" Resist", "") };
                Txt(row, label, 0, 0, 218, step - 4, 25, White, bold: true);
                _values[key] = (row, Txt(row, "", 206, 0, 168, step - 4, 25, key.StartsWith("SV_") ? Green : "ffffff", align: Right, bold: true),
                    Txt(row, "", 319, 0, 55, step - 4, 22, Gold, align: Right, bold: true));
                HoverCard.Attach(row, () => Explain(key));
                y += step;
            }
        }
        Column(964, 114, ["HP", "END", "RUN_SPEED", "MANA"]);
        Column(964, 412, ["STR", "STA", "AGI", "DEX", "WIS", "INT", "CHA"]);
        Column(1378, 114, ["SV_MAGIC", "SV_FIRE", "SV_COLD", "SV_DISEASE", "SV_POISON"], step);
        Column(1378, defense + 48, ["AC", "ATK", "HASTE", "WEIGHT", "FOOD", "DRINK"], step);
        (string Name, Action Open)[] windows = [("Skills", () => OpenSkills?.Invoke()), ("Loot", () => OpenLoot?.Invoke()), ("Book", () => OpenBook?.Invoke()), ("Journal", () => OpenJournal?.Invoke()), ("Lockouts", () => OpenLockouts?.Invoke()), ("Factions", () => OpenFactions?.Invoke())];
        // The footer is as wide as the window, whatever is in it. The key at its end has the height of the row as its width.
        const int foot = 1286, footHigh = 60, from = 58, to = 1786, gap = 10;
        int keyAt = to - footHigh;
        float each = (keyAt - from) / (float)windows.Length;
        _windows = [.. windows.Select((w, i) => Btn(p, w.Name, from + (int)(i * each), foot, (int)((i + 1) * each) - (int)(i * each) - gap, footHigh, w.Open, size: 24))];
        _keys = Btn(p, "", keyAt, foot, footHigh, footHigh, () => OpenKeyring?.Invoke());
        Icon(_keys, KeyPicture, 4, 4, footHigh - 8);
        HoverCard.Attach(_keys, () => [Card.Hint("Keyring")]);
        _close = Btn(p, "×", 1704, 56, 52, 52, Close, size: 32);
        _character.Changed += OnCharacterChanged;
        Refresh();
        SetOpen(false);
    }

    public void Refresh()
    {
        var c = _character;
        _identity.Text = $"Level {c.Level} {c.RaceName} {c.ClassName}\nof {_city}";
        foreach (var line in c.GetAttributeLines())
        {
            if (!_values.TryGetValue(line.Key, out var ui)) continue;
            ui.value.Text = line.Key switch { "HP" => $"{c.Hp} / {c.MaxHp}", "END" => $"{c.Endurance} / {c.MaxEndurance}", "MANA" => c.MaxMana == 0 ? "—" : $"{c.Mana} / {c.MaxMana}", _ => line.Value };
            int bonus = line.Key is "STR" or "STA" or "AGI" or "DEX" or "INT" or "WIS" or "CHA" && StatIds.TryParseCode(line.Key, out StatId stat)
                ? (int)line.Total - c.GetRacialBaseStat(stat) - c.GetClassAdjustment(stat) : 0;
            ui.value.Position = new(bonus != 0 ? 150 : 206, 0);
            ui.bonus.Text = bonus == 0 ? "" : bonus.ToString("+0;−0");
            ui.bonus.AddThemeColorOverride("font_color", new Color(bonus < 0 ? Card.Bad : Green));
        }
        ShowNeeds(c);
        foreach (var (slot, b) in _gear)
        {
            var item = c.GetEquippedItem(slot);
            _wornCounts[slot].Count(c.EquippedCount(slot));
            if (_worn[slot].Id == item?.Id && _wornIcons == GameIcons.Version) continue;
            Folio.Discard(_worn[slot].Icon);
            if (item == null)
            {
                _worn[slot] = (null, EmptySlot(b, slot, 0, 0, 108));
                continue;
            }
            var (symbol, tone) = ItemSymbol(item);
            _worn[slot] = (item.Id, Icon(b, symbol, 0, 0, 108, tone));
        }
        _wornIcons = GameIcons.Version;
        ShadeSlots();
        _helmetLight.AddThemeStyleboxOverride("panel", c.HidesHelmet ? Unlit : Lit);
        UpdateBag();
        _doll.SetCharacter(c, _assetsRoot);
    }

    private const int LightSide = 16;
    private Panel _helmetLight = null!;
    private Button _helmetToggle = null!;
    internal Panel HelmetLightForTest => _helmetLight;
    internal Button HelmetToggleForTest => _helmetToggle;
    // Lit while the helmet shows, dark while it is hidden.
    private static readonly StyleBoxFlat Lit = Lamp("ffd766", "fff3c4", glow: 7), Unlit = Lamp("14161c", "6a6152", glow: 0);

    private static StyleBoxFlat Lamp(string fill, string edge, int glow)
    {
        var lamp = Style(fill, edge, LightSide / 2);
        (lamp.ShadowColor, lamp.ShadowSize) = (new Color(fill) with { A = .45f }, glow);
        return lamp;
    }

    /// <summary>The light beside the helmet's slot, which shows or hides it. More than the light can be clicked, since it is tiny.</summary>
    private void AddHelmetLight(Control p, int x, int y)
    {
        const int wide = 36, high = 44;
        _helmetToggle = Btn(p, "", x + 2, y - high / 2, wide, high, () =>
        {
            _character.HideHelmet(!_character.HidesHelmet);
            Refresh();
            InventoryChanged?.Invoke();
        });
        foreach (string state in new[] { "normal", "pressed" }) _helmetToggle.AddThemeStyleboxOverride(state, new StyleBoxEmpty());
        _helmetToggle.AddThemeStyleboxOverride("hover", Style("ffffff14", "00000000", 10));
        _helmetLight = Box(_helmetToggle, (wide - LightSide) / 2, (high - LightSide) / 2, LightSide, LightSide);
        HoverCard.Attach(_helmetToggle, () => [Card.Hint("Show or hide your helmet")]);
    }

    private void ShowNeeds(CharacterState c)
    {
        void Show(string key, string value, bool bad)
        {
            var (_, label, _) = _values[key];
            label.Text = value;
            label.AddThemeColorOverride("font_color", new Color(bad ? Card.Bad : "ffffff"));
        }
        Show("WEIGHT", $"{c.CarriedWeight / 10} / {c.WeightLimit / 10}", c.Overload > 0f);
        Show("FOOD", Appetite.Describe(c.Appetite.Food, false), c.Appetite.IsHungry);
        Show("DRINK", Appetite.Describe(c.Appetite.Drink, true), c.Appetite.IsThirsty);
    }

    /// <summary>What a number on the sheet is made of.</summary>
    private Card[] Explain(string key)
    {
        if (key == "FOOD") return [new Card("", 0, "Food", "How long the last meal lasts. You eat by yourself when you have food with you, the first in your bags.", corner: Appetite.Describe(_character.Appetite.Food, false))];
        if (key == "DRINK") return [new Card("", 0, "Drink", "How long the last drink lasts. You drink by yourself when you have water with you, the first in your bags.", corner: Appetite.Describe(_character.Appetite.Drink, true))];
        var line = _character.GetAttributeLines().First(l => l.Key == key);
        var card = new Card("", 0, line.Label, line.Note, corner: line.Value);
        if (line.Parts.Count > 0) card.Line();
        foreach (var part in line.Parts) card.Part(part.Source, part.IsStart ? line.Write(part.Amount) : (part.Amount < 0 ? "−" : "+") + line.Write(Math.Abs(part.Amount)), part.Counts);
        return [card];
    }

    internal static string Pounds(int tenths) => FormattableString.Invariant($"{tenths / 10f:0.#}");

    private void HideItem() => HoverCard.Hide(this);
    internal Button EquipmentButton(EquipSlot slot) => _gear[slot];
    internal Rect2? ItemTipBounds => HoverCard.BoundsForTest(this);
    private void OnCharacterChanged()
    {
        if (_open) Refresh();
    }

    public override void _Process(double delta)
    {
        if (!_open) return;

        ShadeSlots();
        _refreshAccum += delta;
        if (_refreshAccum < 0.2) return;
        _refreshAccum = 0;
        Refresh();
    }

    public override void _ExitTree()
    {
        _character.Changed -= OnCharacterChanged;
    }

    internal static List<string> EffectEffectParts(ActiveEffect effect)
    {
        var parts = new List<string>();
        foreach (KeyValuePair<StatId, int> kv in effect.StatModifiers)
            if (kv.Value != 0) parts.Add($"{StatIds.Code(kv.Key)} {kv.Value:+0;−0}");
        foreach (KeyValuePair<string, int> kv in effect.ResistModifiers)
            if (kv.Value != 0) parts.Add($"{ResistShortName(kv.Key)} {kv.Value:+0;−0}");
        if (effect.AcModifier != 0) parts.Add($"AC {effect.AcModifier:+0;−0}");
        if (effect.HpPerTick != 0) parts.Add($"HP {effect.HpPerTick:+0;−0}/tick");
        if (effect.ManaPerTick != 0) parts.Add($"Mana {effect.ManaPerTick:+0;−0}/tick");
        if (effect.EndurancePerTick != 0) parts.Add($"Endurance {effect.EndurancePerTick:+0;−0}/tick");
        if (effect.RunSpeedPct != 0f) parts.Add($"Run Speed {effect.RunSpeedPct:+0.#;−0.#}%");
        if (effect.HastePct != 0f) parts.Add($"Haste {effect.HastePct:+0.#;−0.#}%");
        if (effect.SnarePct > 0f && !effect.OnlySlowsFeet) parts.Add($"Run Speed {-effect.SnarePct:0.#}%");
        if (effect.SlowPct != 0f) parts.Add($"{(effect.OnlySlowsFeet || effect.IsSnare && effect.SnarePct == 0f ? "Run Speed" : "Attack Speed")} {-effect.SlowPct:+0.#;−0.#}%");
        if (effect.ExtraHastePct != 0f) parts.Add($"Extra haste {effect.ExtraHastePct:+0.#;−0.#}%");
        if (effect.AttackModifier != 0) parts.Add($"Attack {effect.AttackModifier:+0;−0}");
        if (effect.MaxHpModifier != 0) parts.Add($"Max HP {effect.MaxHpModifier:+0;−0}");
        if (effect.MaxManaModifier != 0) parts.Add($"Max Mana {effect.MaxManaModifier:+0;−0}");
        if (effect.DamageShield != 0) parts.Add($"Damage shield {effect.DamageShield}");
        if (effect.Rune > 0) parts.Add($"Absorbs {effect.Rune}");
        if (effect.IsInvisible) parts.Add("Invisible");
        if (effect.HidesFromUndead) parts.Add("Hidden from the undead");
        if (effect.IsInvulnerable) parts.Add("Invulnerable");
        if (effect.IsLevitating) parts.Add("Levitating");
        if (effect.SeesInvisible) parts.Add("Sees the invisible");
        if (effect.CallsFamiliar) parts.Add("Has a familiar");
        if (effect.SharesSight) parts.Add("Sees through other eyes");
        if (effect.HidesFromAnimals) parts.Add("Unseen by animals");
        if (effect.NightSight != NightSight.None) parts.Add(effect.NightSight.ToString());
        if (effect.SpellRune > 0) parts.Add($"Soaks up {effect.SpellRune} damage from spells");
        if (effect.ArcheryPct != 0) parts.Add($"{effect.ArcheryPct:+0;−0}% arrow damage");
        if (effect.CastingSkill != 0) parts.Add($"{effect.CastingSkill:+0;−0} casting skill");
        if (effect.HatePct != 0) parts.Add($"{effect.HatePct:+0;−0}% threat");
        if (effect.HasMagicHands) parts.Add("Weapons count as magic");
        if (effect.SingingSkill != 0) parts.Add("Stronger singing");
        if (effect.DeathSave > 0) parts.Add("May save you from death");
        if (effect.BreathesWater) parts.Add("Breathes under water");
        if (effect.IsNourished) parts.Add("Needs no food or drink");
        if (effect.IllusionRace != 0) parts.Add("Illusion");
        if (effect.IsRoot) parts.Add("Rooted");
        if (effect.IsMez) parts.Add("Mezzed");
        if (effect.IsStun) parts.Add("Stunned");
        if (effect.IsSilence) parts.Add("Silenced");
        if (effect.IsBlind) parts.Add("Blinded");
        if (effect.IsCharm) parts.Add("Charmed");
        if (effect.IsFear) parts.Add("Feared");
        if (effect.IsLull) parts.Add("Calmed");
        if (effect.IsBusy) parts.Add("Distracted");
        if (effect.MissPct != 0) parts.Add($"{effect.MissPct}% of its attacks miss");
        if (effect.RecoilDamage != 0) parts.Add($"Hurts itself for {effect.RecoilDamage} with every hit");
        if (effect.HpPerTickGrowth != 0) parts.Add($"{effect.HpPerTickGrowth:+0;−0} more HP with every tick");
        if (effect.IsFearless) parts.Add("Cannot be frightened");
        if (effect.StopsScreech) parts.Add("Immune to screeches");
        if (effect.IsPrismatic) parts.Add("Prismatic, with Kerafyrm's shadow, while the breastplate is on");
        if (effect.IsSpider) parts.Add("Webs do not hold you, no spells");
        if (effect.LendsVoice) parts.Add("Speaks for its owner");
        if (effect.MountSpell != 0) parts.Add("Mounted");
        if (effect.ZoomPercent != 0) parts.Add("Sees farther");
        if (effect.ProcSpell != 0) parts.Add(CombatEngine.ProcSpell(effect.ProcSpell) is { } proc ? $"Weapon may cast {proc.Name}" : "Weapon has a spell of its own");
        if (effect.FocusSpell != 0) parts.Add((ClassSpells.Get(effect.FocusSpell)?.Spell ?? ItemSpells.Get(effect.FocusSpell)) is { } focus ? ClassSpells.Describe(focus, 1, 1).TrimEnd('.') : "Strengthens other spells");
        if (effect.TiedTo != null) parts.Add("Shares damage through a thread");
        if (effect.Count != 0) parts.Add(effect.Id switch
        {
            CombatEngine.SilkEffect => $"Absorbs {effect.Count}",
            CombatEngine.LinkEffect => $"{effect.Count} damage left to pass on",
            CombatEngine.EggsEffect => $"{effect.Count} of {CombatEngine.EggsToHatch} eggs",
            _ => $"{effect.Count} left",
        });
        // What some effects do is in the code that knows their name.
        if (effect.Id == CombatEngine.WrappedEffect) parts.Add("No other cocoon yet");
        else if (effect.Id == CombatEngine.EggsEffect && effect.Count == 0) parts.Add("No eggs take hold");
        else if (effect.Id == ClassSkills.HideEffect) parts.Add("Hidden from most creatures");
        // What a cure has to remove comes last.
        void Cure(string what, int counters) { if (counters > 0) parts.Add($"{what} ({counters} {(counters == 1 ? "counter" : "counters")})"); }
        Cure("Poison", effect.PoisonCounters);
        Cure("Disease", effect.DiseaseCounters);
        Cure("Curse", effect.CurseCounters);
        return parts;
    }

    private static string ResistShortName(string code) => code.ToUpperInvariant() switch
    {
        "SV_MAGIC" => "MR",
        "SV_FIRE" => "FR",
        "SV_COLD" => "CR",
        "SV_DISEASE" => "DR",
        "SV_POISON" => "PR",
        _ => code.ToUpperInvariant(),
    };

    // ----------------------------------------------------------------- open/close

    public void Open()
    {
        if (_open) return;
        SetOpen(true);
        _refreshAccum = 0;
        Refresh();
    }

    public void Close()
    {
        if (!_open) return;
        SetOpen(false);
    }

    public void Toggle()
    {
        if (_open) Close();
        else Open();
    }

    private void SetOpen(bool open)
    {
        HideItem();
        _doll.AdjustZoom(0);
        _open = open;
        if (!open && _bags.Count == 0) PutDownOwn();
        UpdateBag();
        _doll.ProcessMode = open ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
        Visible = open;
        if (_root != null) _root.Visible = open;
    }
}
