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
    private readonly Dictionary<EquipSlot, Label> _wornCounts = new();
    private readonly Dictionary<string, (Control row, Label value, Label bonus)> _values = new();
    private readonly Label _xpLabel;
    private readonly Control _xpFill;
    private const int XpWidth = 784;
    private int _wornIcons;
    private bool _open;
    private double _refreshAccum;
    private Panel? _tip;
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
            var (icon, tone) = Symbol(slot);
            var b = _gear[slot] = Btn(p, "", x, y, 108, 108, () => { });
            _worn[slot] = (null, Icon(b, icon, 0, 0, 108, tone));
            Txt(p, ItemDatabase.SlotDisplayName(slot).ToUpperInvariant(), x - 17, y + 110, 142, 34, 17, Muted, align: Center, space: 2);
            _wornCounts[slot] = Txt(b, "", 4, 72, 98, 34, 21, Gold, align: Right, bold: true);
            _wornCounts[slot].ZIndex = 1;
            b.MouseEntered += () => ShowItem(_character.GetEquippedItem(slot), used: _character.EquippedUsed(slot));
            b.MouseExited += HideItem;
            FollowRow(b, () => _tip);
            BindGear(b, slot);
        }
        Box(p, 930, 196, 856, 1298);
        Section(p, "Vitals", 964, 220, 374); Section(p, "Resists", 1378, 220, 374);
        Section(p, "Attributes", 964, 516, 374); Section(p, "Defense", 1378, 574, 374);
        Txt(p, "Experience", 964, 970, 210, 40, 22, Muted);
        _xpLabel = Txt(p, "", 1180, 970, 572, 40, 22, "d0c6b5", align: Right, bold: true);
        Box(p, 964, 1012, XpWidth + 4, 12, "06080c", Line, 6);
        _xpFill = Box(p, 966, 1014, XpWidth, 8, "7fd48e", "7fd48e", 4);
        BuildInventory(p);
        void Column(int x, int y, string[] keys)
        {
            foreach (string key in keys)
            {
                var row = At(p, new Control(), x, y, 374, 54);
                string label = key switch { "HP" => "Health", "END" => "Endurance", "RUN_SPEED" => "Run Speed", "WEIGHT" => "Weight", "FOOD" => "Food", "DRINK" => "Drink", _ => FindLine(key)?.Label.Replace(" Resist", "") ?? key };
                Txt(row, label, 0, 0, 218, 54, 25, White, bold: true);
                _values[key] = (row, Txt(row, "", 206, 0, 168, 54, 25, key.StartsWith("SV_") ? Green : "ffffff", align: Right, bold: true),
                    Txt(row, "", 319, 0, 55, 54, 22, Gold, align: Right, bold: true));
                y += 58;
            }
        }
        Column(964, 266, ["HP", "END", "RUN_SPEED", "MANA"]);
        Column(964, 564, ["STR", "STA", "AGI", "DEX", "WIS", "INT", "CHA"]);
        Column(1378, 266, ["SV_MAGIC", "SV_FIRE", "SV_COLD", "SV_DISEASE", "SV_POISON"]);
        Column(1378, 622, ["AC", "ATK", "HASTE", "WEIGHT", "FOOD", "DRINK"]);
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
        string progressed = $"{c.ExperienceIntoLevel:N0} / {c.ExperienceSpanForLevel:N0}";
        _xpLabel.Text = c.ExperienceDebt > 0 ? $"{progressed}   •   {c.ExperienceDebt:N0} debt" : progressed;
        float progress = Math.Clamp((float)c.ExperienceIntoLevel / Math.Max(1, c.ExperienceSpanForLevel), 0, 1);
        _xpFill.Size = new Vector2(XpWidth * progress, 8);
        _xpFill.Visible = progress > 0;
        _badge.Text = $"Level {c.Level}   •   {progressed} XP";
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
            _wornCounts[slot].Text = c.EquippedCount(slot) is > 1 and var count ? $"×{count}" : "";
            b.Modulate = item == null || _carriedGear == slot ? new Color(1, 1, 1, .26f) : Colors.White;
            if (_worn[slot].Id == item?.Id && _wornIcons == GameIcons.Version) continue;
            _worn[slot].Icon.QueueFree();
            var (symbol, tone) = item == null ? Symbol(slot) : ItemSymbol(item);
            _worn[slot] = (item?.Id, Icon(b, symbol, 0, 0, 108, tone));
        }
        _wornIcons = GameIcons.Version;
        UpdateBag();
        UpdateMelody();
        _doll.SetCharacter(c, _assetsRoot);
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

    private void HideItem() { _tip?.Hide(); _tip?.QueueFree(); _tip = null; }
    internal Button EquipmentButton(EquipSlot slot) => _gear[slot];
    internal Rect2? ItemTipBounds => _tip?.GetGlobalRect();
    private void ShowItem(ItemDef? item, Control? root = null, int used = 0, int quantity = 1)
    {
        HideItem();
        if (item == null || IsCarrying || GetViewport().GuiIsDragging()) return;
        root ??= _root;
        var (symbol, tone) = ItemSymbol(item);
        var t = _tip = Tip(root, 624, symbol, tone, item.Name, $"{string.Join(" / ", item.Slots.Select(ItemDatabase.SlotDisplayName).Distinct())}  —  {(item.IsWeapon ? item.WeaponSkill : item.ItemType)}");
        int y = 166;
        void Fact(string key, string value)
        {
            Txt(t, key, 34, y, 180, 46, 25, White, bold: true);
            Txt(t, value, 218, y, 368, 46, 25, "ffffff", bold: true);
            y += 46;
        }
        if (quantity > 1) Fact("Quantity", quantity.ToString());
        if (item.IsWeapon)
        {
            Fact("Skill", item.WeaponSkill.Replace("1HSlash", "1H Slash"));
            Fact("Damage", item.WeaponDamage.ToString());
            if (item.WeaponDelay > 0) Fact("Delay", item.WeaponDelay.ToString());
            if (item.Range > 0) Fact("Range", item.Range.ToString());
            if (item.WeaponDamage > 0 && item.WeaponDelay > 0) Fact("Ratio", $"1 : {(double)item.WeaponDelay / item.WeaponDamage:0.##}");
        }
        else if (item.IsArrow)
        {
            Fact("Damage", item.WeaponDamage.ToString());
            if (item.Range > 0) Fact("Range", item.Range.ToString());
        }
        else if (item.Ac != 0 || item.Kind is ItemKind.Armor or ItemKind.Shield) Fact("Armor Class", item.Ac.ToString());
        foreach (var (stat, n) in item.Stats.Where(k => (k.Key != "AC" || item.IsWeapon) && k.Value != 0)) Fact(stat, n.ToString("+0;-0"));
        if (item.HastePct != 0) Fact("Haste", $"{item.HastePct}%");
        if (item.RunSpeedPct != 0) Fact("Run Speed", $"{item.RunSpeedPct}%");
        if (item.Weight > 0) Fact("Weight", Pounds(item.Weight));
        if (item.IsUsable && item.ChargesLeft(used) is >= 0 and var left) Fact("Charges", $"{left} of {item.ChargesLeft(0)}");
        string description = item.Description;
        if (string.IsNullOrWhiteSpace(description))
            description = item.Id == "rusty_long_sword" ? "A pitted blade issued to new adventurers." : $"{item.Name} · {ItemDatabase.SlotDisplayName(item.Slot)}";
        Rule(t, 34, y + 18, 556); Section(t, "Description", 34, y + 36, 556);
        var body = Txt(t, description, 34, y + 78, 554, 96, 25, "d6cebf", wrap: true);
        y += 96 + Math.Max(96, (int)body.GetMinimumSize().Y);
        Rule(t, 34, y, 556); Section(t, "Properties", 34, y + 20, 556);
        y += 70;
        if (item.AllowedClasses.Count > 0)
        {
            Txt(t, "–   " + DisplayClassList(item.AllowedClasses), 34, y, 556, 94, 23, Muted, wrap: true);
            y += 98;
        }
        if (item.IsWeapon) { Txt(t, "–   Two-Handed: " + (item.WeaponVisual?.IsTwoHanded == true ? "Yes" : "No"), 34, y, 556, 42, 24, Muted); y += 42; }
        if (item.IsUsable) { Txt(t, "–   Right-click to use", 34, y, 556, 42, 24, Muted); y += 42; }
        Txt(t, "–   Value: " + FormatCoins(item.ValueCopper), 34, y, 556, 42, 24, Muted);
        t.Size = new(624, y + 74);
        Follow(t, root.GetLocalMousePosition());
    }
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

    private static List<string> EffectEffectParts(ActiveEffect effect)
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

    internal static string EffectTooltip(ActiveEffect effect, bool duration = true)
    {
        var sb = new StringBuilder();
        string name = string.IsNullOrWhiteSpace(effect.Name) ? effect.Id : effect.Name;
        sb.AppendLine(name);
        sb.AppendLine((effect.IsDebuff ? "Debuff" : "Buff") + (string.IsNullOrWhiteSpace(effect.Source) ? "" : $" - source: {effect.Source}"));
        if (duration) sb.AppendLine(effect.DurationSeconds <= 0f
            ? "Duration: permanent until removed"
            : $"Remaining: {Math.Max(0f, effect.RemainingSeconds):0.0}s of {effect.DurationSeconds:0.0}s");
        List<string> parts = EffectEffectParts(effect);
        if (parts.Count == 0) sb.Append("No stat modifiers (utility effect).");
        else sb.Append("Modifiers: " + string.Join(", ", parts));
        return sb.ToString().TrimEnd();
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

    private static string StatDisplayName(string code) => code.ToUpperInvariant() switch
    {
        "STR" => "STR",
        "STA" => "STA",
        "AGI" => "AGI",
        "DEX" => "DEX",
        "WIS" => "WIS",
        "INT" => "INT",
        "CHA" => "CHA",
        "HP" => "HP",
        "MANA" => "Mana",
        "END" => "Endurance",
        "AC" => "AC",
        "ATK" => "Attack",
        "HASTE" => "Haste",
        "SV_MAGIC" => "Magic Resist",
        "SV_FIRE" => "Fire Resist",
        "SV_COLD" => "Cold Resist",
        "SV_DISEASE" => "Disease Resist",
        "SV_POISON" => "Poison Resist",
        "SV_MAGIC_RESIST" => "Magic Resist",
        _ => code.ToUpperInvariant(),
    };

    private static string FormatCoins(int copper) => CampCheck.Game.Items.Currency.Format(copper);

    private static string DisplayClassList(IReadOnlyList<string> allowed)
    {
        var names = new List<string>();
        foreach (string raw in allowed)
        {
            string norm = ItemDatabase.NormalizeClassName(raw);
            if (norm.Length == 0) continue;
            string pretty = char.ToUpperInvariant(norm[0]) + norm[1..].ToLowerInvariant();
            names.Add(pretty);
        }
        return string.Join(", ", names);
    }

    /// <summary>Full hover tooltip for an equipment slot, including visual look and weapon data.</summary>
    public string GetEquipmentTooltip(string slotName)
    {
        if (string.IsNullOrWhiteSpace(slotName)) return "";
        string wanted = NormalizeSlotQuery(slotName);
        foreach (EquipSlot slot in AllSlots)
        {
            string enumName = NormalizeSlotQuery(slot.ToString());
            string displayName = NormalizeSlotQuery(ItemDatabase.SlotDisplayName(slot));
            if (wanted.Equals(enumName, StringComparison.OrdinalIgnoreCase) ||
                wanted.Equals(displayName, StringComparison.OrdinalIgnoreCase))
                return BuildEquipmentTooltip(slot, _character.GetEquippedItem(slot));
        }
        return "";
    }

    private static string NormalizeSlotQuery(string value)
        => value.Trim().Replace(" ", "").Replace("_", "").Replace("-", "");

    private static string BuildEquipmentTooltip(EquipSlot slot, ItemDef? item)
    {
        string slotName = ItemDatabase.SlotDisplayName(slot);
        var sb = new StringBuilder();
        if (item == null)
        {
            sb.AppendLine(slotName);
            sb.Append("Empty - no item equipped.");
            return sb.ToString().TrimEnd();
        }

        sb.AppendLine(item.Name);
        string typeLine = $"{slotName}  -  {item.ItemType}";
        if (item.LevelRequirement > 1) typeLine += $"  -  required level {item.LevelRequirement}";
        sb.AppendLine(typeLine);

        if (item.IsWeapon)
        {
            sb.AppendLine($"Weapon: {item.WeaponDamage} damage / {item.WeaponDelay} delay" +
                          (string.IsNullOrWhiteSpace(item.WeaponSkill) ? "" : $"  -  skill {item.WeaponSkill}"));
            if (item.WeaponDamage > 0 && item.WeaponDelay > 0)
                sb.AppendLine($"Damage ratio: {(double)item.WeaponDamage / item.WeaponDelay:0.00}");
            if (item.WeaponVisual != null)
            {
                sb.AppendLine($"Model: {item.WeaponVisual.ModelKey} ({item.WeaponVisual.Style})  -  {item.WeaponVisual.LengthMeters:0.00} m" +
                              (item.WeaponVisual.IsTwoHanded ? "  -  two-handed" : "") +
                              (item.WeaponVisual.IsRanged ? "  -  ranged" : ""));
                sb.AppendLine($"Weapon tint: {item.WeaponVisual.TintHex}");
            }
        }
        else if (item.Ac != 0)
        {
            sb.AppendLine($"Armor Class: {item.Ac}");
        }

        var statParts = new List<string>();
        foreach (KeyValuePair<string, int> kv in item.Stats)
        {
            if (kv.Value == 0) continue;
            if (!item.IsWeapon && kv.Key.Equals("AC", StringComparison.OrdinalIgnoreCase)) continue;
            statParts.Add($"{StatDisplayName(kv.Key)} {kv.Value:+0;-0}");
        }
        if (item.RunSpeedPct != 0) statParts.Add($"Run Speed {item.RunSpeedPct:+0;-0}%");
        if (item.HastePct != 0) statParts.Add($"Haste {item.HastePct:+0;-0}%");
        if (statParts.Count > 0) sb.AppendLine("Stats: " + string.Join(", ", statParts));

        ArmorVisualDef visual = EquipmentVisualResolver.ResolveArmorVisual(slot, item);
        if (item.WeaponVisual == null)
            sb.AppendLine($"Look: {visual.TextureKey}  -  {visual.Material}  -  tint {visual.TintHex}");
        if (!string.IsNullOrWhiteSpace(item.Description)) sb.AppendLine(item.Description);
        if (item.AllowedClasses.Count > 0) sb.AppendLine("Classes: " + DisplayClassList(item.AllowedClasses));
        sb.Append($"Value: {FormatCoins(item.ValueCopper)}");
        return sb.ToString().TrimEnd();
    }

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
