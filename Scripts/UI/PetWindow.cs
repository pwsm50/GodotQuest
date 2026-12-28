using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The player's pet: its name, health and effects, and a button for every order. It is there as long as the pet is.</summary>
internal partial class PetWindow : Panel
{
    internal const int Wide = 456, High = 156;

    private static readonly (PetCommand Order, string Title, string Tip)[] Orders =
    [
        (PetCommand.Attack, "Attack", "Sends the pet at your target"),
        (PetCommand.BackOff, "Back off", "Ends its fight"),
        (PetCommand.Follow, "Follow", "It stays at your side"),
        (PetCommand.Guard, "Guard", "It stays at this spot"),
        (PetCommand.Sit, "Sit", "It sits and heals faster"),
        (PetCommand.Taunt, "Taunt", "It draws its foe away from you"),
        (PetCommand.Hold, "Hold", "It only fights on your word. Takes Pet Discipline."),
        (PetCommand.GetLost, "Get lost", "Sends the pet away for good"),
    ];

    private readonly Label _name, _foe, _value;
    private readonly ProgressBar _health;
    private readonly EffectStrip _effects;
    private readonly Dictionary<PetCommand, (Button Button, bool On)> _buttons = [];

    internal event Action<PetCommand>? Ordered;

    internal PetWindow()
    {
        Name = "PetWindow";
        MouseFilter = MouseFilterEnum.Stop;
        AddThemeStyleboxOverride("panel", Style("101219ed", "78613b", 16));
        _name = Txt(this, "", 18, 3, 250, 34, 24, Gold, true);
        _name.ClipText = true;
        _foe = Txt(this, "", 268, 8, 170, 26, 17, "c3bbab", align: Right);
        _foe.ClipText = true;
        _health = At(this, new ProgressBar { ShowPercentage = false, MouseFilter = MouseFilterEnum.Ignore }, 18, 40, Wide - 36, 18);
        _health.AddThemeStyleboxOverride("background", Style("090b11cf", "383234", 4, 1));
        _health.AddThemeStyleboxOverride("fill", Style("b84544", "b84544", 4, 0));
        _value = Txt(_health, "", 106, -6, Wide - 152, 28, 17, White, align: Right, bold: true);
        for (int i = 0; i < Orders.Length; i++)
        {
            var (order, title, tip) = Orders[i];
            var button = Btn(this, title, 14 + i % 4 * 108, 68 + i / 4 * 41, 104, 36, () => Ordered?.Invoke(order), size: 17);
            button.TooltipText = tip;
            _buttons[order] = (button, false);
        }
        _effects = new EffectStrip(null) { SingleRow = true };
        AddChild(_effects);
        Hide();
    }

    internal void Show(PetState? pet)
    {
        Visible = pet is { IsAlive: true };
        if (pet == null || !Visible) return;
        Write(_name, pet.Name);
        Write(_foe, pet.Target is { IsAlive: true } foe ? foe.Name : "");
        _health.MaxValue = Math.Max(1, pet.MaxHp);
        _health.Value = pet.Hp;
        Write(_value, $"{pet.Hp} / {pet.MaxHp}");
        foreach (PetCommand order in _buttons.Keys.ToList())
        {
            bool on = order switch
            {
                PetCommand.Follow => pet.Order == PetOrder.Follow,
                PetCommand.Guard => pet.Order == PetOrder.Guard,
                PetCommand.Sit => pet.Order == PetOrder.Sit,
                PetCommand.Taunt => pet.Taunts,
                PetCommand.Hold => pet.Holds,
                _ => false,
            };
            if (_buttons[order].On == on) continue;
            Mark(_buttons[order].Button, on);
            _buttons[order] = (_buttons[order].Button, on);
        }
        _effects.Sync(pet.Shown.ToList());
        _effects.FitBar(Wide - 36);
        _effects.Position = new(18, High + 2);
    }

    private static void Write(Label label, string text) { if (label.Text != text) label.Text = text; }
}
