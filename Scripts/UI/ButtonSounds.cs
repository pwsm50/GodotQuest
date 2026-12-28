using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// EverQuest's click for every button in the menus and windows. Hotbar slots stay quiet, because what they start has its own sound.
/// Only the player at this computer hears it.
/// </summary>
internal sealed partial class ButtonSounds : Node
{
    internal const string Sound = "button_1";
    private readonly AudioStreamPlayer _click = new() { VolumeDb = -8f };
    internal int Clicks { get; private set; }

    internal ButtonSounds(string assetsRoot)
    {
        Name = "ButtonSounds";
        // A window that pauses the game has buttons too.
        ProcessMode = ProcessModeEnum.Always;
        ClassicSounds.Open(assetsRoot);
        AddChild(_click);
    }

    public override void _Input(InputEvent input)
    {
        if (input is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true }
            || !Clicked(GetViewport().GuiGetHoveredControl())) return;
        Clicks++;
        _click.Stream ??= ClassicSounds.Shared?.Get(Sound);
        if (_click.Stream != null) _click.Play();
    }

    internal static bool Clicked(Control? under)
        => under is BaseButton { Disabled: false } && !ActionBarUI.IsSlot(under);
}
