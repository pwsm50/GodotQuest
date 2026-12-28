using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The player's pet: its name, health and effects, and a button for every order. It is there as long as the pet is.</summary>
internal partial class PetWindow : Panel
{
    internal const int Wide = 456, High = 156;

    /// <summary>An order with its button, and its picture on a hotbar.</summary>
    internal sealed record OrderButton(PetCommand Order, string Title, string Tip, string Symbol, int Tone);

    internal static readonly OrderButton[] Orders =
    [
        new(PetCommand.Attack, "Attack", "Sends the pet at your target", "MainHand", 2),
        new(PetCommand.BackOff, "Back off", "Ends its fight", "wind", 1),
        new(PetCommand.Follow, "Follow", "It stays at your side", "Feet", 4),
        new(PetCommand.Guard, "Guard", "It stays at this spot", "shield", 1),
        new(PetCommand.Sit, "Sit", "It sits and heals faster", "moon", 6),
        new(PetCommand.Taunt, "Taunt", "It draws its foe away from you", "wave", 2),
        new(PetCommand.Hold, "Hold", "It only fights on your word. Takes Pet Discipline.", "Neck", 5),
        new(PetCommand.GetLost, "Get lost", "Sends the pet away for good", "star", 5),
    ];

    private readonly Label _name, _foe, _value;
    private readonly ProgressBar _health;
    private readonly EffectStrip _effects;
    private readonly Dictionary<PetCommand, (Button Button, bool On)> _buttons = [];

    private readonly Button _items;

    internal event Action<PetCommand>? Ordered;
    internal event Action? ItemsAsked;
    internal Button ItemsButtonForTest => _items;

    internal PetWindow()
    {
        Name = "PetWindow";
        MouseFilter = MouseFilterEnum.Stop;
        AddThemeStyleboxOverride("panel", Style("101219ed", "78613b", 16));
        _name = Txt(this, "", 18, 3, 212, 34, 24, Gold, true);
        _name.ClipText = true;
        _foe = Txt(this, "", 234, 8, 134, 26, 17, "c3bbab", align: Right);
        _foe.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        _items = Btn(this, "Items", 376, 5, 66, 30, () => ItemsAsked?.Invoke(), size: 17);
        _health = At(this, new ProgressBar { ShowPercentage = false, MouseFilter = MouseFilterEnum.Ignore }, 18, 40, Wide - 36, 18);
        _health.AddThemeStyleboxOverride("background", Style("090b11cf", "383234", 4, 1));
        _health.AddThemeStyleboxOverride("fill", Style("b84544", "b84544", 4, 0));
        _value = Txt(_health, "", 106, -6, Wide - 152, 28, 17, White, align: Right, bold: true);
        for (int i = 0; i < Orders.Length; i++)
        {
            var (order, title, tip, symbol, tone) = Orders[i];
            var button = Btn(this, title, 14 + i % 4 * 108, 68 + i / 4 * 41, 104, 36, () => Ordered?.Invoke(order), size: 17);
            button.TooltipText = tip + "\nDrag it to a hotbar to use it from there.";
            button.SetDragForwarding(Callable.From<Vector2, Variant>(_ =>
            {
                var preview = new Control { MouseFilter = MouseFilterEnum.Ignore };
                Icon(preview, symbol, -32, -32, 64, tone);
                button.SetDragPreview(preview);
                return ActionBarUI.PetPrefix + order;
            }), default, default);
            _buttons[order] = (button, false);
        }
        _effects = new EffectStrip(null) { SingleRow = true };
        AddChild(_effects);
        Hide();
    }

    internal void Show(PetState? pet)
    {
        Visible = pet is { IsAlive: true };
        string tip = $"What it carries ({KeyBindings.Name(GameAction.PetInventory)})";
        if (_items.TooltipText != tip) _items.TooltipText = tip;
        if (pet == null || !Visible) return;
        Write(_name, pet.Name);
        Write(_foe, pet.Target is { IsAlive: true } foe ? foe.Name : "");
        _health.MaxValue = Math.Max(1, pet.MaxHp);
        _health.Value = pet.Hp;
        Write(_value, $"{pet.Hp} / {pet.MaxHp}");
        foreach (PetCommand order in _buttons.Keys.ToList())
        {
            bool on = IsOn(pet, order);
            if (_buttons[order].On == on) continue;
            Mark(_buttons[order].Button, on);
            _buttons[order] = (_buttons[order].Button, on);
        }
        _effects.Sync(pet.Shown.ToList());
        _effects.FitBar(Wide - 36);
        _effects.Position = new(18, High + 2);
    }

    internal Button ButtonForTest(PetCommand order) => _buttons[order].Button;

    /// <summary>Whether the pet is doing this now.</summary>
    internal static bool IsOn(PetState pet, PetCommand order) => order switch
    {
        PetCommand.Follow => pet.Order == PetOrder.Follow,
        PetCommand.Guard => pet.Order == PetOrder.Guard,
        PetCommand.Sit => pet.Order == PetOrder.Sit,
        PetCommand.Taunt => pet.Taunts,
        PetCommand.Hold => pet.Holds,
        _ => false,
    };

    private static void Write(Label label, string text) { if (label.Text != text) label.Text = text; }
}
