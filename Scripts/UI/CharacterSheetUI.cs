using static CampCheck.UI.Folio;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using CampCheck.Game.Characters;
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

    private static readonly Dictionary<string, string> AttributeAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["str"] = "STR",
        ["strength"] = "STR",
        ["sta"] = "STA",
        ["stamina"] = "STA",
        ["agi"] = "AGI",
        ["agility"] = "AGI",
        ["dex"] = "DEX",
        ["dexterity"] = "DEX",
        ["wis"] = "WIS",
        ["wisdom"] = "WIS",
        ["int"] = "INT",
        ["intelligence"] = "INT",
        ["cha"] = "CHA",
        ["charisma"] = "CHA",
        ["runspeed"] = "RUN_SPEED",
        ["run_speed"] = "RUN_SPEED",
        ["run speed"] = "RUN_SPEED",
        ["spd"] = "RUN_SPEED",
        ["speed"] = "RUN_SPEED",
        ["movement speed"] = "RUN_SPEED",
        ["movement"] = "RUN_SPEED",
        ["hp"] = "HP",
        ["hit points"] = "HP",
        ["hitpoints"] = "HP",
        ["health"] = "HP",
        ["mana"] = "MANA",
        ["mp"] = "MANA",
        ["end"] = "END",
        ["endurance"] = "END",
        ["stamina pool"] = "END",
        ["ac"] = "AC",
        ["armor class"] = "AC",
        ["armor"] = "AC",
        ["atk"] = "ATK",
        ["attack"] = "ATK",
        ["attack power"] = "ATK",
        ["haste"] = "HASTE",
        ["mr"] = "SV_MAGIC",
        ["sv_magic"] = "SV_MAGIC",
        ["magic resist"] = "SV_MAGIC",
        ["magic"] = "SV_MAGIC",
        ["fr"] = "SV_FIRE",
        ["sv_fire"] = "SV_FIRE",
        ["fire resist"] = "SV_FIRE",
        ["fire"] = "SV_FIRE",
        ["cr"] = "SV_COLD",
        ["sv_cold"] = "SV_COLD",
        ["cold resist"] = "SV_COLD",
        ["cold"] = "SV_COLD",
        ["dr"] = "SV_DISEASE",
        ["sv_disease"] = "SV_DISEASE",
        ["disease resist"] = "SV_DISEASE",
        ["disease"] = "SV_DISEASE",
        ["pr"] = "SV_POISON",
        ["sv_poison"] = "SV_POISON",
        ["poison resist"] = "SV_POISON",
        ["poison"] = "SV_POISON",
    };

    private readonly CharacterState _character;
    private readonly string? _assetsRoot;
    private readonly Control _root;
    private readonly CharacterDollView _doll;
    private readonly Label _badge, _identity;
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

    /// <summary>What an empty slot shows: EverQuest's own picture, or the drawn symbol, which is much brighter and has to be faint.</summary>
    internal static (string Symbol, int Tone, Color Shade) EmptySymbol(EquipSlot slot)
    {
        var (name, tone) = Symbol(slot);
        return GameIcons.Slot(name) is { } picture ? (picture, 0, Colors.White) : (name, tone, Faint);
    }
    private static readonly Color Faint = new(1, 1, 1, .26f);

    internal IEnumerable<Control> RowsForTest => _values.Values.Select(v => v.row);

    public CharacterSheetUI(CharacterState character, string? assetsRoot = null)
    {
        _character = character;
        _assetsRoot = assetsRoot;
        Name = "CharacterSheet";
        Layer = 20;
        _root = Root(this, "CharacterSheetRoot");
        var city = StartLocationResolver.Get(character.Draft).CityName;
        var p = Window(_root, 1840, 1600, "CHARACTER", $"{character.Name} · {character.RaceName} {character.ClassName} of {city}",
            "person", Close, out _badge, out _, "Hover an equipped item for its details    •    Gold numbers show bonuses from gear and bonus points",
            "");
        Txt(p, character.Name, 184, 190, 572, 60, 40, Gold, true, Center);
        _identity = Txt(p, "", 184, 248, 572, 40, 23, Muted, align: Center);
        Box(p, 194, 514, 552, 552, "0a0d13", "29231c", 276);
        _doll = new CharacterDollView { CustomMinimumSize = Vector2.Zero };
        _doll.SetAutoRotate(false);
        At(p, _doll, 180, 296, 580, 1002);
        _doll.TooltipText = "Drag to rotate   ·   Scroll to zoom";
        for (int i = 0; i < LeftSlots.Length; i++)
            AddSlot(LeftSlots[i], 58, 202 + i * 144);
        for (int i = 0; i < RightSlots.Length; i++)
            AddSlot(RightSlots[i], 774, 202 + i * 164);
        for (int i = 0; i < LowerSlots.Length; i++)
            AddSlot(LowerSlots[i], 200 + i * 144, 1310);

        void AddSlot(EquipSlot slot, int x, int y)
        {
            var (icon, tone, _) = EmptySymbol(slot);
            var b = _gear[slot] = Btn(p, "", x, y, 108, 108, () => { });
            _worn[slot] = (null, Icon(b, icon, 0, 0, 108, tone));
            Txt(p, ItemDatabase.SlotDisplayName(slot).ToUpperInvariant(), x - 17, y + 110, 142, 34, 17, Muted, align: Center, space: 2);
            _wornCounts[slot] = new StackBadge(b, 108);
            HoverCard.Attach(b, () => !IsCarrying && _character.GetEquippedItem(slot) is { } item
                ? ItemCards.For(_character, item, new InventoryItem { Id = item.Id, Count = _character.EquippedCount(slot), Used = _character.EquippedUsed(slot) }, compare: false) : []);
            if (slot == EquipSlot.Head) AddHelmetLight(p, x + 108, y + 54);
            BindGear(b, slot);
        }
        Box(p, 930, 196, 856, 1298);
        Section(p, "Vitals", 964, 220, 374); Section(p, "Resists", 1378, 220, 374);
        Section(p, "Attributes", 964, 516, 374);
        // Closer together for a bard, whose Melody slots go below.
        int step = character.Class == ClassId.Bard ? 42 : 58, defense = step == 58 ? 574 : 480;
        Section(p, "Defense", 1378, defense, 374);
        BuildInventory(p);
        void Column(int x, int y, string[] keys, int step = 58)
        {
            foreach (string key in keys)
            {
                var row = At(p, new Control(), x, y, 374, step - 4);
                string label = key switch { "HP" => "Health", "END" => "Endurance", "RUN_SPEED" => "Run Speed", "WEIGHT" => "Weight", "FOOD" => "Food", "DRINK" => "Drink", _ => FindLine(key)?.Label.Replace(" Resist", "") ?? key };
                Txt(row, label, 0, 0, 218, step - 4, 25, White, bold: true);
                _values[key] = (row, Txt(row, "", 206, 0, 168, step - 4, 25, key.StartsWith("SV_") ? Green : "ffffff", align: Right, bold: true),
                    Txt(row, "", 319, 0, 55, step - 4, 22, Gold, align: Right, bold: true));
                y += step;
            }
        }
        Column(964, 266, ["HP", "END", "RUN_SPEED", "MANA"]);
        Column(964, 564, ["STR", "STA", "AGI", "DEX", "WIS", "INT", "CHA"]);
        Column(1378, 266, ["SV_MAGIC", "SV_FIRE", "SV_COLD", "SV_DISEASE", "SV_POISON"], step);
        Column(1378, defense + 48, ["AC", "ATK", "HASTE", "WEIGHT", "FOOD", "DRINK"], step);
        Btn(p, "Skills", 1362, 1528, 112, 56, () => OpenSkills?.Invoke(), size: 21);
        Btn(p, "Loot", 1486, 1528, 112, 56, () => OpenLoot?.Invoke(), size: 21);
        Btn(p, "Book", 1610, 1528, 100, 56, () => OpenBook?.Invoke(), size: 21);
        Btn(p, "J", 1722, 1528, 62, 56, () => OpenJournal?.Invoke(), size: 21).TooltipText = "Quest Journal";
        _character.Changed += OnCharacterChanged;
        Refresh();
        SetOpen(false);
    }

    public void Refresh()
    {
        var c = _character;
        _badge.Text = $"Level {c.Level}";
        _identity.Text = $"{c.RaceName}  ·  {c.ClassName}  ·  Level {c.Level}";
        foreach (var line in c.GetAttributeLines())
        {
            if (!_values.TryGetValue(line.Key, out var ui)) continue;
            ui.row.TooltipText = line.Tooltip;
            ui.value.Text = line.Key switch { "HP" => $"{c.Hp} / {c.MaxHp}", "END" => $"{c.Endurance} / {c.MaxEndurance}", "MANA" => c.MaxMana == 0 ? "—" : $"{c.Mana} / {c.MaxMana}", "RUN_SPEED" => $"{100 + c.RunSpeedPercent:0.#}%", _ => line.Value };
            int bonus = 0;
            if (line.Key is "STR" or "STA" or "AGI" or "DEX" or "INT" or "WIS" or "CHA"
                && int.TryParse(line.BaseValue, out int start) && int.TryParse(line.Value, out int total)) bonus = total - start + c.GetCreationBonus(StatIds.All.First(stat => StatIds.Code(stat) == line.Key));
            ui.value.Position = new(bonus != 0 ? 150 : 206, 0);
            ui.bonus.Text = bonus == 0 ? "" : bonus.ToString("+0;-0");
        }
        ShowNeeds(c);
        foreach (var (slot, b) in _gear)
        {
            var item = c.GetEquippedItem(slot);
            _wornCounts[slot].Count(c.EquippedCount(slot));
            b.Modulate = item == null ? EmptySymbol(slot).Shade : _carriedGear == slot ? Faint : Colors.White;
            if (_worn[slot].Id == item?.Id && _wornIcons == GameIcons.Version) continue;
            Folio.Discard(_worn[slot].Icon);
            var (empty, emptyTone, _) = EmptySymbol(slot);
            var (symbol, tone) = item == null ? (empty, emptyTone) : ItemSymbol(item);
            _worn[slot] = (item?.Id, Icon(b, symbol, 0, 0, 108, tone));
        }
        _wornIcons = GameIcons.Version;
        _helmetLight.AddThemeStyleboxOverride("panel", c.HidesHelmet ? Unlit : Lit);
        UpdateBag();
        UpdateMelody();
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
        void Show(string key, string value, bool bad, string tip)
        {
            var (row, label, _) = _values[key];
            label.Text = value;
            label.AddThemeColorOverride("font_color", new Color(bad ? "e2705f" : "ffffff"));
            row.TooltipText = tip;
        }
        Show("WEIGHT", $"{c.CarriedWeight / 10} / {c.WeightLimit / 10}", c.Overload > 0f,
            "Pounds carried, and as much as your strength bears.\nMore than that makes you slower and less agile.\nTen coins weigh a pound. A bank keeps what you leave there.");
        Show("FOOD", Appetite.Describe(c.Appetite.Food, false), c.Appetite.IsHungry, "How long the last meal lasts.\nYou eat by yourself when you have food with you, the first in your bags.");
        Show("DRINK", Appetite.Describe(c.Appetite.Drink, true), c.Appetite.IsThirsty, "How long the last drink lasts.\nYou drink by yourself when you have water with you, the first in your bags.");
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

        _refreshAccum += delta;
        if (_refreshAccum < 0.2) return;
        _refreshAccum = 0;
        Refresh();
    }

    public override void _ExitTree()
    {
        _character.Changed -= OnCharacterChanged;
    }

    private static string DescribeEffect(ActiveEffect effect)
    {
        string name = string.IsNullOrWhiteSpace(effect.Name) ? effect.Id : effect.Name;
        string source = string.IsNullOrWhiteSpace(effect.Source) ? "" : $" - {effect.Source}";
        string duration = effect.DurationSeconds <= 0f ? "Permanent" : $"{Math.Max(0f, effect.RemainingSeconds):0}s left";
        List<string> parts = EffectEffectParts(effect);
        string glyph = string.IsNullOrWhiteSpace(effect.IconGlyph) ? "*" : effect.IconGlyph;
        string changes = parts.Count == 0 ? "no stat change" : string.Join(", ", parts);
        return $"{glyph} {name}{source}  -  {duration}  -  {changes}";
    }

    internal static List<string> EffectEffectParts(ActiveEffect effect)
    {
        var parts = new List<string>();
        foreach (KeyValuePair<StatId, int> kv in effect.StatModifiers)
            if (kv.Value != 0) parts.Add($"{StatIds.Code(kv.Key)} {kv.Value:+0;-0}");
        foreach (KeyValuePair<string, int> kv in effect.ResistModifiers)
            if (kv.Value != 0) parts.Add($"{ResistShortName(kv.Key)} {kv.Value:+0;-0}");
        if (effect.AcModifier != 0) parts.Add($"AC {effect.AcModifier:+0;-0}");
        if (effect.HpPerTick != 0) parts.Add($"HP {effect.HpPerTick:+0;-0}/tick");
        if (effect.ManaPerTick != 0) parts.Add($"Mana {effect.ManaPerTick:+0;-0}/tick");
        if (effect.EndurancePerTick != 0) parts.Add($"Endurance {effect.EndurancePerTick:+0;-0}/tick");
        if (effect.RunSpeedPct != 0f) parts.Add($"Run Speed {effect.RunSpeedPct:+0.#;-0.#}%");
        if (effect.HastePct != 0f) parts.Add($"Haste {effect.HastePct:+0.#;-0.#}%");
        if (effect.SlowPct != 0f) parts.Add($"Slow {effect.SlowPct:+0.#;-0.#}%");
        if (effect.AttackModifier != 0) parts.Add($"Attack {effect.AttackModifier:+0;-0}");
        if (effect.MaxHpModifier != 0) parts.Add($"Max HP {effect.MaxHpModifier:+0;-0}");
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
        if (effect.ArcheryPct != 0) parts.Add($"{effect.ArcheryPct:+0;-0}% arrow damage");
        if (effect.CastingSkill != 0) parts.Add($"{effect.CastingSkill:+0;-0} casting skill");
        if (effect.HatePct != 0) parts.Add($"{effect.HatePct:+0;-0}% threat");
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
        if (effect.IsCharm) parts.Add("Charmed");
        if (effect.IsFear) parts.Add("Feared");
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

    // ----------------------------------------------------------------- attribute queries (fresh, testable)

    private AttributeLine? FindLine(string? keyOrLabel)
    {
        if (string.IsNullOrWhiteSpace(keyOrLabel)) return null;
        string query = keyOrLabel.Trim();
        IReadOnlyList<AttributeLine> lines = _character.GetAttributeLines();
        foreach (AttributeLine line in lines)
        {
            if (string.Equals(line.Key, query, StringComparison.OrdinalIgnoreCase)) return line;
            if (string.Equals(line.Label, query, StringComparison.OrdinalIgnoreCase)) return line;
        }
        if (AttributeAliases.TryGetValue(query, out string? canonical))
        {
            foreach (AttributeLine line in lines)
                if (string.Equals(line.Key, canonical, StringComparison.OrdinalIgnoreCase)) return line;
        }
        string compact = query.Replace(" ", "").Replace("_", "");
        if (AttributeAliases.TryGetValue(compact, out canonical))
        {
            foreach (AttributeLine line in lines)
                if (string.Equals(line.Key, canonical, StringComparison.OrdinalIgnoreCase)) return line;
        }
        foreach (AttributeLine line in lines)
        {
            if (string.Equals(line.Key.Replace("_", ""), compact, StringComparison.OrdinalIgnoreCase)) return line;
            if (string.Equals(line.Label.Replace(" ", ""), compact, StringComparison.OrdinalIgnoreCase)) return line;
        }
        return null;
    }

    /// <summary>Hover tooltip text for an attribute or derived stat, with base and every modifier source.</summary>
    public string GetAttributeTooltipText(string keyOrLabel)
    {
        AttributeLine? line = FindLine(keyOrLabel);
        return line?.Tooltip ?? "";
    }

    public bool IsAttributeModified(string keyOrLabel)
    {
        AttributeLine? line = FindLine(keyOrLabel);
        return line?.IsModified ?? false;
    }

    public string GetDisplayedAttributeValue(string keyOrLabel)
    {
        AttributeLine? line = FindLine(keyOrLabel);
        return line?.Value ?? "";
    }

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
        if (!open && _bags.Count == 0) PutBack();
        UpdateBag();
        _doll.ProcessMode = open ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
        Visible = open;
        if (_root != null) _root.Visible = open;
    }
}
