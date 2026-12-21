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
/// Classic-style character sheet (C key, wired by the game): all attributes and derived stats with
/// modifier highlighting and source tooltips, active effects, and a rotating character doll surrounded
/// by the 16 equipment slots. Built entirely in code so it works without theme assets.
/// </summary>
public partial class CharacterSheetUI : CanvasLayer
{
    private static readonly EquipSlot[] LeftSlots =
    {
        EquipSlot.Head, EquipSlot.Neck, EquipSlot.Ear1, EquipSlot.Ear2,
        EquipSlot.Face, EquipSlot.Chest, EquipSlot.Arms, EquipSlot.Wrist1,
    };

    private static readonly EquipSlot[] RightSlots =
    {
        EquipSlot.Wrist2, EquipSlot.Hands, EquipSlot.Finger1, EquipSlot.Finger2,
        EquipSlot.Waist, EquipSlot.Legs, EquipSlot.Feet, EquipSlot.MainHand,
    };

    private static readonly EquipSlot[] AllSlots = LeftSlots.Concat(RightSlots).ToArray();

    private static readonly Color ModifierGold = new(1.0f, 0.84f, 0.38f, 1f);
    private static readonly Color PanelInset = new(0.03f, 0.045f, 0.065f, 0.72f);
    private static readonly Color PanelInsetBorder = new(0.20f, 0.23f, 0.27f, 0.9f);

    private static readonly Dictionary<string, string> AttributeAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["str"] = "STR", ["strength"] = "STR",
        ["sta"] = "STA", ["stamina"] = "STA",
        ["agi"] = "AGI", ["agility"] = "AGI",
        ["dex"] = "DEX", ["dexterity"] = "DEX",
        ["wis"] = "WIS", ["wisdom"] = "WIS",
        ["int"] = "INT", ["intelligence"] = "INT",
        ["cha"] = "CHA", ["charisma"] = "CHA",
        ["runspeed"] = "RUN_SPEED", ["run_speed"] = "RUN_SPEED", ["run speed"] = "RUN_SPEED",
        ["spd"] = "RUN_SPEED", ["speed"] = "RUN_SPEED", ["movement speed"] = "RUN_SPEED", ["movement"] = "RUN_SPEED",
        ["hp"] = "HP", ["hit points"] = "HP", ["hitpoints"] = "HP", ["health"] = "HP",
        ["mana"] = "MANA", ["mp"] = "MANA",
        ["end"] = "END", ["endurance"] = "END", ["stamina pool"] = "END",
        ["ac"] = "AC", ["armor class"] = "AC", ["armor"] = "AC",
        ["atk"] = "ATK", ["attack"] = "ATK", ["attack power"] = "ATK",
        ["haste"] = "HASTE",
        ["mr"] = "SV_MAGIC", ["sv_magic"] = "SV_MAGIC", ["magic resist"] = "SV_MAGIC", ["magic"] = "SV_MAGIC",
        ["fr"] = "SV_FIRE", ["sv_fire"] = "SV_FIRE", ["fire resist"] = "SV_FIRE", ["fire"] = "SV_FIRE",
        ["cr"] = "SV_COLD", ["sv_cold"] = "SV_COLD", ["cold resist"] = "SV_COLD", ["cold"] = "SV_COLD",
        ["dr"] = "SV_DISEASE", ["sv_disease"] = "SV_DISEASE", ["disease resist"] = "SV_DISEASE", ["disease"] = "SV_DISEASE",
        ["pr"] = "SV_POISON", ["sv_poison"] = "SV_POISON", ["poison resist"] = "SV_POISON", ["poison"] = "SV_POISON",
    };

    private sealed class AttributeRowUi
    {
        public PanelContainer Card = null!;
        public Label Key = null!;
        public Label Label = null!;
        public Label Value = null!;
        public Label Base = null!;
        public Label Marker = null!;
    }

    private sealed class EquipmentSlotUi
    {
        public PanelContainer Card = null!;
        public Label Glyph = null!;
        public Label Name = null!;
        public Label Slot = null!;
        public Label Badge = null!;
    }

    private readonly CharacterState _character;
    private readonly string? _assetsRoot;
    private readonly Dictionary<string, AttributeRowUi> _attrRows = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<EquipSlot, EquipmentSlotUi> _slotCards = new();
    private readonly List<AttributeLine> _lines = new();

    private readonly StyleBoxFlat _attrStyleNormal;
    private readonly StyleBoxFlat _attrStyleModified;
    private readonly StyleBoxFlat _slotStyleEmpty;
    private readonly StyleBoxFlat _slotStyleEquipped;

    private Control _root = null!;
    private Label _nameLabel = null!;
    private Label _identityLabel = null!;
    private Label _levelLabel = null!;
    private ProgressBar _xpBar = null!;
    private Label _xpText = null!;
    private Label _xpTotal = null!;
    private CharacterDollView _doll = null!;
    private Label _lookCaption = null!;
    private ScrollContainer _effectsScroll = null!;
    private VBoxContainer _effectsBox = null!;
    private string _effectsSignature = "";
    private bool _open;
    private double _refreshAccum;
    private bool _built;

    public bool IsOpen => _open;
    public int EquipmentSlotCount => AllSlots.Length;
    public int DisplayedAttributeCount => _character.GetAttributeLines().Count;
    public CharacterDollView Doll => _doll;
    public string LookCaption => _lookCaption.Text;
    public CharacterState Character => _character;

    public CharacterSheetUI(CharacterState character, string? assetsRoot = null)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
        _assetsRoot = assetsRoot;
        Name = "CharacterSheet";
        Layer = 20;
        Visible = false;

        _attrStyleNormal = UiKit.PanelStyle(PanelInset, PanelInsetBorder, 8, 1, 8);
        _attrStyleModified = UiKit.PanelStyle(new Color(0.09f, 0.072f, 0.04f, 0.88f), new Color(1.0f, 0.84f, 0.38f, 0.95f), 8, 2, 8);
        _slotStyleEmpty = UiKit.PanelStyle(new Color(0.032f, 0.042f, 0.058f, 0.72f), new Color(0.18f, 0.20f, 0.24f, 0.9f), 8, 1, 8);
        _slotStyleEquipped = UiKit.PanelStyle(new Color(0.075f, 0.07f, 0.058f, 0.9f), new Color(0.74f, 0.62f, 0.38f, 0.95f), 8, 2, 8);

        _lines.AddRange(_character.GetAttributeLines());
        BuildUi();
        _built = true;
        _character.Changed += OnCharacterChanged;
        Refresh();
        SetOpen(false);
        SetProcess(true);
    }

    private void BuildUi()
    {
        _root = new Control
        {
            Name = "CharacterSheetRoot",
            MouseFilter = Control.MouseFilterEnum.Stop,
            Visible = false,
        };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var dim = new ColorRect
        {
            Color = new Color(0.008f, 0.012f, 0.02f, 0.78f),
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        _root.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var frame = new PanelContainer
        {
            Name = "CharacterSheetPanel",
            CustomMinimumSize = new Vector2(3260, 1320),
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        frame.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.Gold, 14, 2, 22));
        center.AddChild(frame);

        var main = UiKit.VBox(12);
        frame.AddChild(main);

        // Title row.
        var header = UiKit.HBox(14);
        var title = UiKit.Label("CHARACTER SHEET", 34, UiKit.Gold);
        title.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(title);
        header.AddChild(UiKit.Spacer());
        _nameLabel = UiKit.Label("", 32, UiKit.Text);
        _nameLabel.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(_nameLabel);
        _identityLabel = UiKit.Label("", 20, UiKit.Muted);
        _identityLabel.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(_identityLabel);
        _levelLabel = UiKit.Label("LEVEL 1", 26, UiKit.Gold);
        _levelLabel.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(_levelLabel);

        var close = new Button
        {
            Text = "Close  [C]",
            CustomMinimumSize = new Vector2(180, 46),
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        close.AddThemeFontSizeOverride("font_size", 20);
        close.AddThemeColorOverride("font_color", UiKit.Text);
        close.AddThemeStyleboxOverride("normal", UiKit.PanelStyle(UiKit.PanelBg, UiKit.PanelBorder, 6, 1, 8));
        close.AddThemeStyleboxOverride("hover", UiKit.PanelStyle(new Color(0.10f, 0.12f, 0.16f, 0.96f), UiKit.Gold, 6, 1, 8));
        close.AddThemeStyleboxOverride("pressed", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.Gold, 6, 1, 8));
        close.Pressed += Close;
        header.AddChild(close);
        main.AddChild(header);

        // Experience row.
        var xpRow = UiKit.HBox(12);
        var xpCaption = UiKit.Label("EXPERIENCE", 16, UiKit.Muted, false);
        xpCaption.VerticalAlignment = VerticalAlignment.Center;
        xpRow.AddChild(xpCaption);
        _xpBar = UiKit.Bar(UiKit.Accent, 24, 0, out _xpText, "");
        _xpBar.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _xpBar.MouseFilter = Control.MouseFilterEnum.Stop;
        _xpText.AddThemeFontSizeOverride("font_size", 17);
        xpRow.AddChild(_xpBar);
        _xpTotal = UiKit.Label("", 16, UiKit.Muted, false);
        _xpTotal.VerticalAlignment = VerticalAlignment.Center;
        xpRow.AddChild(_xpTotal);
        main.AddChild(xpRow);

        // Main body: equipment + doll on the left, attributes/effects on the right.
        var body = UiKit.HBox(18);
        body.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        main.AddChild(body);

        body.AddChild(BuildEquipmentSection());
        body.AddChild(BuildAttributeSection());
    }

    private Control BuildEquipmentSection()
    {
        var section = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        section.AddThemeConstantOverride("separation", 8);

        var headingRow = UiKit.HBox(10);
        headingRow.AddChild(UiKit.Label("EQUIPMENT", 22, UiKit.Gold));
        headingRow.AddChild(UiKit.Spacer());
        headingRow.AddChild(UiKit.Label("Hover an item for its stats and look", 16, UiKit.Muted, false));
        section.AddChild(headingRow);

        var columns = UiKit.HBox(12);
        columns.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        section.AddChild(columns);

        var leftCol = UiKit.VBox(8);
        leftCol.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        foreach (EquipSlot slot in LeftSlots) leftCol.AddChild(CreateSlotCard(slot));
        columns.AddChild(leftCol);

        var dollCol = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(620, 820),
            SizeFlagsHorizontal = Control.SizeFlags.Fill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        dollCol.AddThemeConstantOverride("separation", 4);
        _doll = new CharacterDollView
        {
            CustomMinimumSize = new Vector2(620, 760),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        dollCol.AddChild(_doll);
        _lookCaption = UiKit.Label("Unarmored - cloth01 - unarmed", 16, UiKit.Muted, false);
        _lookCaption.HorizontalAlignment = HorizontalAlignment.Center;
        _lookCaption.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        dollCol.AddChild(_lookCaption);
        var rotateHint = UiKit.Label("Drag the doll to rotate it", 14, UiKit.Muted, false);
        rotateHint.HorizontalAlignment = HorizontalAlignment.Center;
        dollCol.AddChild(rotateHint);
        columns.AddChild(dollCol);

        var rightCol = UiKit.VBox(8);
        rightCol.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        foreach (EquipSlot slot in RightSlots) rightCol.AddChild(CreateSlotCard(slot));
        columns.AddChild(rightCol);

        return section;
    }

    private Control CreateSlotCard(EquipSlot slot)
    {
        var card = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(350, 86),
        };
        card.AddThemeStyleboxOverride("panel", _slotStyleEmpty);

        var row = UiKit.HBox(8);
        row.SizeFlagsVertical = Control.SizeFlags.ExpandFill;

        var glyph = UiKit.Label("?", 30, UiKit.Muted, false);
        glyph.CustomMinimumSize = new Vector2(38, 0);
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        row.AddChild(glyph);

        var textBox = UiKit.VBox(1);
        textBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        textBox.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        textBox.Alignment = BoxContainer.AlignmentMode.Center;
        var name = UiKit.Label("Empty", 19, UiKit.Text, false);
        name.ClipText = true;
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        textBox.AddChild(name);
        var slotLabel = UiKit.Label(ItemDatabase.SlotDisplayName(slot), 14, UiKit.Muted, false);
        slotLabel.ClipText = true;
        textBox.AddChild(slotLabel);
        row.AddChild(textBox);

        var badge = UiKit.Label("", 17, UiKit.Gold, false);
        badge.CustomMinimumSize = new Vector2(66, 0);
        badge.HorizontalAlignment = HorizontalAlignment.Right;
        badge.VerticalAlignment = VerticalAlignment.Center;
        row.AddChild(badge);

        card.AddChild(row);
        _slotCards[slot] = new EquipmentSlotUi
        {
            Card = card,
            Glyph = glyph,
            Name = name,
            Slot = slotLabel,
            Badge = badge,
        };
        return card;
    }

    private Control BuildAttributeSection()
    {
        var section = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        section.AddThemeConstantOverride("separation", 8);

        var headingRow = UiKit.HBox(10);
        headingRow.AddChild(UiKit.Label("ATTRIBUTES", 22, UiKit.Gold));
        headingRow.AddChild(UiKit.Spacer());
        headingRow.AddChild(UiKit.Label("Gold = modified by equipment, buffs, or debuffs", 16, ModifierGold, false));
        section.AddChild(headingRow);

        var legend = UiKit.Label("Hover any value to see every modifier source. Run speed, hit points, mana, endurance, AC, attack, haste and resists are included.", 16, UiKit.Muted, false);
        legend.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        section.AddChild(legend);

        var grid = new GridContainer
        {
            Columns = 2,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
        };
        grid.AddThemeConstantOverride("h_separation", 10);
        grid.AddThemeConstantOverride("v_separation", 6);
        foreach (AttributeLine line in _lines)
        {
            grid.AddChild(CreateAttributeCard(line));
        }
        section.AddChild(grid);

        var effectsPanel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0, 170),
        };
        effectsPanel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(PanelInset, PanelInsetBorder, 8, 1, 12));
        var effectsOuter = UiKit.VBox(6);
        effectsOuter.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        var effectsHeader = UiKit.HBox(8);
        effectsHeader.AddChild(UiKit.Label("ACTIVE EFFECTS", 20, UiKit.Gold));
        effectsHeader.AddChild(UiKit.Spacer());
        effectsHeader.AddChild(UiKit.Label("Buffs, debuffs, and their sources", 15, UiKit.Muted, false));
        effectsOuter.AddChild(effectsHeader);

        _effectsScroll = new ScrollContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0, 100),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
        };
        _effectsBox = UiKit.VBox(3);
        _effectsBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _effectsScroll.AddChild(_effectsBox);
        effectsOuter.AddChild(_effectsScroll);
        effectsPanel.AddChild(effectsOuter);
        section.AddChild(effectsPanel);
        return section;
    }

    private Control CreateAttributeCard(AttributeLine line)
    {
        var card = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0, 64),
        };
        card.AddThemeStyleboxOverride("panel", _attrStyleNormal);

        var row = UiKit.HBox(8);
        var key = UiKit.Label(AttributeAbbreviation(line.Key), 17, UiKit.Gold, false);
        key.CustomMinimumSize = new Vector2(50, 0);
        key.VerticalAlignment = VerticalAlignment.Center;
        row.AddChild(key);

        var name = UiKit.Label(line.Label, 21, UiKit.Text, false);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        name.VerticalAlignment = VerticalAlignment.Center;
        name.ClipText = true;
        row.AddChild(name);

        var baseLabel = UiKit.Label("", 15, UiKit.Muted, false);
        baseLabel.VerticalAlignment = VerticalAlignment.Center;
        baseLabel.HorizontalAlignment = HorizontalAlignment.Right;
        baseLabel.CustomMinimumSize = new Vector2(100, 0);
        baseLabel.MouseFilter = Control.MouseFilterEnum.Stop;
        row.AddChild(baseLabel);

        var value = UiKit.Label(line.Value, 27, UiKit.Text, true);
        value.CustomMinimumSize = new Vector2(156, 0);
        value.HorizontalAlignment = HorizontalAlignment.Right;
        value.VerticalAlignment = VerticalAlignment.Center;
        value.MouseFilter = Control.MouseFilterEnum.Stop;
        row.AddChild(value);

        var marker = UiKit.Label("", 18, ModifierGold, false);
        marker.CustomMinimumSize = new Vector2(22, 0);
        marker.HorizontalAlignment = HorizontalAlignment.Center;
        marker.VerticalAlignment = VerticalAlignment.Center;
        row.AddChild(marker);

        card.AddChild(row);
        _attrRows[line.Key] = new AttributeRowUi
        {
            Card = card,
            Key = key,
            Label = name,
            Value = value,
            Base = baseLabel,
            Marker = marker,
        };
        return card;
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

    /// <summary>Re-reads level, XP, stats, equipment, active effects, and visual look.</summary>
    public void Refresh()
    {
        if (!_built) return;

        _nameLabel.Text = _character.Name;
        _identityLabel.Text = $"{_character.RaceName} {_character.GenderName} {_character.ClassName}  -  {_character.DeityName}";
        _levelLabel.Text = $"LEVEL {_character.Level}";

        long into = _character.ExperienceIntoLevel;
        long span = Math.Max(1, _character.ExperienceSpanForLevel);
        _xpBar.MaxValue = span;
        bool maxLevel = _character.Level >= CharacterState.MaxLevel;
        _xpBar.Value = maxLevel ? span : Math.Clamp(into, 0, span);
        _xpText.Text = maxLevel
            ? $"MAX LEVEL {_character.Level}  -  {_character.Experience:N0} total XP"
            : $"{into:N0} / {span:N0} XP  ({100.0 * into / span:0.0}%)";
        _xpTotal.Text = $"TOTAL {_character.Experience:N0} XP";
        _xpBar.TooltipText = $"Level {_character.Level} experience: {into:N0} of {span:N0} XP ({100.0 * into / span:0.0}%)\nTotal experience: {_character.Experience:N0}";

        // Attributes and derived stats.
        _lines.Clear();
        _lines.AddRange(_character.GetAttributeLines());
        foreach (AttributeLine line in _lines)
        {
            if (!_attrRows.TryGetValue(line.Key, out AttributeRowUi? row)) continue;
            row.Label.Text = line.Label;
            row.Key.Text = AttributeAbbreviation(line.Key);
            row.Value.Text = string.IsNullOrEmpty(line.Value) ? "-" : line.Value;
            bool showBase = !string.IsNullOrEmpty(line.BaseValue) && !string.Equals(line.BaseValue, line.Value, StringComparison.Ordinal);
            row.Base.Text = showBase ? $"base {line.BaseValue}" : "";
            row.Marker.Text = line.IsModified ? "◆" : "";
            row.Card.AddThemeStyleboxOverride("panel", line.IsModified ? _attrStyleModified : _attrStyleNormal);
            Color valueColor = line.IsModified ? ModifierGold : UiKit.Text;
            row.Value.AddThemeColorOverride("font_color", valueColor);
            row.Marker.AddThemeColorOverride("font_color", ModifierGold);
            string tooltip = line.Tooltip;
            row.Card.TooltipText = tooltip;
            row.Value.TooltipText = tooltip;
            row.Base.TooltipText = tooltip;
            row.Marker.TooltipText = tooltip;
        }

        // Equipment cards, look caption, and doll.
        EquippedLook look = EquipmentVisualResolver.BuildLook(_character.EquippedItems());
        foreach (EquipSlot slot in AllSlots)
        {
            if (!_slotCards.TryGetValue(slot, out EquipmentSlotUi? ui)) continue;
            ItemDef? item = _character.GetEquippedItem(slot);
            string tooltip = BuildEquipmentTooltip(slot, item);
            ui.Card.TooltipText = tooltip;
            ui.Card.AddThemeStyleboxOverride("panel", item != null ? _slotStyleEquipped : _slotStyleEmpty);
            ui.Glyph.Text = item == null ? "·" : (string.IsNullOrWhiteSpace(item.IconGlyph) ? "?" : item.IconGlyph);
            ui.Glyph.AddThemeColorOverride("font_color", item == null ? UiKit.Muted : CharacterDollView.ParseColor(item.IconColorHex, UiKit.Gold));
            ui.Name.Text = item?.Name ?? "Empty";
            ui.Name.AddThemeColorOverride("font_color", item == null ? UiKit.Muted : UiKit.Text);
            ui.Slot.Text = ItemDatabase.SlotDisplayName(slot);
            ui.Badge.Text = SlotBadge(item);
        }

        _doll.SetCharacter(_character, _assetsRoot);
        if (_character.EquippedItemIds.Count == 0)
            _lookCaption.Text = "Unarmored  -  cloth01  -  unarmed";
        else
            _lookCaption.Text = $"{look.BaseMaterial}  -  {look.BaseTexture}  -  tint {look.BaseTint}  -  weapon {look.WeaponModelKey}";

        RebuildEffects();
    }

    private void RebuildEffects()
    {
        var signature = new StringBuilder();
        foreach (ActiveEffect effect in _character.ActiveEffects)
        {
            signature.Append(effect.Id).Append('|')
                .Append(effect.Name).Append('|')
                .Append((int)Math.Ceiling(Math.Max(0f, effect.RemainingSeconds))).Append('|')
                .Append(effect.StatModifiers.Count).Append('|')
                .Append(effect.AcModifier).Append(';');
        }
        string sig = signature.ToString();
        if (sig == _effectsSignature) return;
        _effectsSignature = sig;

        foreach (Node child in _effectsBox.GetChildren())
        {
            _effectsBox.RemoveChild(child);
            child.QueueFree();
        }

        if (_character.ActiveEffects.Count == 0)
        {
            _effectsBox.AddChild(UiKit.Label("No active buffs or debuffs.", 17, UiKit.Muted, false));
            return;
        }

        foreach (ActiveEffect effect in _character.ActiveEffects)
        {
            Label line = UiKit.Label(DescribeEffect(effect), 17, effect.IsDebuff ? UiKit.Bad : ModifierGold, false);
            line.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            line.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            line.MouseFilter = Control.MouseFilterEnum.Stop;
            line.TooltipText = EffectTooltip(effect);
            _effectsBox.AddChild(line);
        }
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
        if (effect.RunSpeedPct != 0f) parts.Add($"Run Speed {effect.RunSpeedPct:+0.#;-0.#}%");
        if (effect.HastePct != 0f) parts.Add($"Haste {effect.HastePct:+0.#;-0.#}%");
        if (effect.SlowPct != 0f) parts.Add($"Slow {effect.SlowPct:+0.#;-0.#}%");
        if (effect.IsRoot) parts.Add("Rooted");
        if (effect.IsMez) parts.Add("Mezzed");
        if (effect.IsStun) parts.Add("Stunned");
        if (effect.IsSilence) parts.Add("Silenced");
        if (effect.IsCharm) parts.Add("Charmed");
        if (effect.IsFear) parts.Add("Feared");
        return parts;
    }

    private static string EffectTooltip(ActiveEffect effect)
    {
        var sb = new StringBuilder();
        string name = string.IsNullOrWhiteSpace(effect.Name) ? effect.Id : effect.Name;
        sb.AppendLine(name);
        sb.AppendLine((effect.IsDebuff ? "Debuff" : "Buff") + (string.IsNullOrWhiteSpace(effect.Source) ? "" : $" - source: {effect.Source}"));
        sb.AppendLine(effect.DurationSeconds <= 0f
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

    private static string AttributeAbbreviation(string key) => key.ToUpperInvariant() switch
    {
        "RUN_SPEED" => "SPD",
        "SV_MAGIC" => "MR",
        "SV_FIRE" => "FR",
        "SV_COLD" => "CR",
        "SV_DISEASE" => "DR",
        "SV_POISON" => "PR",
        _ => key.ToUpperInvariant(),
    };

    private static string SlotBadge(ItemDef? item)
    {
        if (item == null) return "";
        if (item.IsWeapon) return $"{item.WeaponDamage}/{item.WeaponDelay}";
        if (item.Ac != 0) return $"AC {item.Ac}";
        string? bestCode = null;
        int bestValue = 0;
        foreach (KeyValuePair<string, int> kv in item.Stats)
        {
            if (kv.Value == 0) continue;
            if (Math.Abs(kv.Value) > Math.Abs(bestValue))
            {
                bestCode = kv.Key;
                bestValue = kv.Value;
            }
        }
        if (bestCode != null) return $"{StatDisplayName(bestCode)} {bestValue:+0;-0}";
        if (item.HastePct != 0) return $"Haste {item.HastePct}%";
        if (item.RunSpeedPct != 0) return $"Spd {item.RunSpeedPct}%";
        return "";
    }

    private static string FormatCoins(int copper)
    {
        if (copper <= 0) return "0c";
        int pp = copper / 1000;
        int gp = copper / 100 % 10;
        int sp = copper / 10 % 10;
        int cp = copper % 10;
        var parts = new List<string>();
        if (pp > 0) parts.Add($"{pp}pp");
        if (gp > 0) parts.Add($"{gp}gp");
        if (sp > 0) parts.Add($"{sp}sp");
        if (cp > 0) parts.Add($"{cp}cp");
        return parts.Count == 0 ? "0c" : string.Join(" ", parts);
    }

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
        if (item.Slot != EquipSlot.MainHand || !item.IsWeapon)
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
        _open = open;
        Visible = open;
        if (_root != null) _root.Visible = open;
    }
}
