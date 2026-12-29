using CampCheck.Game;
using CampCheck.UI;
using Godot;

namespace CampCheck;

/// <summary>The interface of this character, and trying on that of another one. It all stays on the player's own computer.</summary>
public partial class GameplaySession
{
    internal LookWindow Looks { get; private set; } = null!;

    private void InitializeLooks()
    {
        AddChild(Looks = new LookWindow { Try = TryLook, Done = EndLook });
        UiEdit.LooksWanted += OpenLooks;
    }

    internal string? ChatIdForTest => _chatId;

    internal void OpenLooks()
    {
        if (_chatId == null) return;
        if (UiEdit.IsEditing) UiEdit.ExitEditMode();
        Looks.Open(_chatId);
    }

    private void TryLook(UiLook look)
    {
        var bars = ActionBar.Snapshot();
        UiLooks.Try(_chatId!, look, bars);
        ReadLook(look.Id == _chatId ? UiLooks.BarsBefore(_chatId) : look.Bars);
    }

    private void EndLook(bool keep)
    {
        var bars = UiLooks.BarsBefore(_chatId!);
        if (bars == null) return;
        UiLooks.End(_chatId!, keep);
        if (!keep) ReadLook(bars);
    }

    /// <summary>Every window goes where the files of this character have it now.</summary>
    private void ReadLook(HotbarSave[]? bars)
    {
        Chat.Reread(UiLooks.ChatFile(_chatId!));
        if (bars is { Length: > 0 }) ActionBar.Arrange(bars);
        if (FloatingPanel.InTest) return;
        FloatingPanel.ReadAll();
        UiEdit.Reread();
        // Closed windows may still wait for their turn to enter the scene.
        AddAllWaiting();
        Read(this);
        Read(_world.Hud);
        static void Read(Node node)
        {
            if (node is ILook look) look.ReadLook();
            foreach (var child in node.GetChildren()) Read(child);
        }
    }
}
