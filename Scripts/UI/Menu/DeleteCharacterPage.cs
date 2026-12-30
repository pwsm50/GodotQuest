using static CampCheck.UI.Folio;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.UI;

/// <summary>Asks before a character is deleted. It cannot be undone, so the player types the character's name first.</summary>
internal sealed partial class DeleteCharacterPage : Control
{
    private const int W = 940, H = 600;
    private readonly Button _delete, _keep;
    private readonly LineEdit _name;
    private readonly Label _status;
    private bool _busy;

    internal CharacterSave Save { get; }
    internal event Action? Closed;
    internal event Action? Confirmed;

    internal DeleteCharacterPage(CharacterSave save, string? server)
    {
        Save = save;
        Name = "DeleteCharacterPage";
        MouseFilter = MouseFilterEnum.Stop;
        var draft = save.Draft;
        var dim = new ColorRect { Color = new Color(.012f, .016f, .026f, .8f), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var box = Box(this, 0, 0, W, H, "101219", "7a3a30", 16);
        Corners(box, W, H);
        Txt(box, $"Delete {draft.Name}?", 60, 36, W - 120, 72, 48, Gold, true);
        Rule(box, 60, 116, W - 120);
        Txt(box, $"Level {save.Level} {ClassicCharacterData.GetRace(draft.Race).Name} {ClassicCharacterData.GetClass(draft.Class).Name}, {(server == null ? "on this computer" : "on " + server)}",
            60, 134, W - 120, 40, 25, White, bold: true);
        Txt(box, "Their level, money, items, bank, spells and quests are deleted with them. This cannot be undone, and there is no copy to bring them back from.",
            60, 182, W - 120, 100, 24, "e0a598", wrap: true);
        Txt(box, $"Type {draft.Name} to confirm:", 60, 304, W - 120, 40, 24, "d8d0c0");
        _name = At(box, new LineEdit { Name = "NameAgain", MaxLength = 40 }, 60, 350, W - 120, 62);
        Field(_name, 27);
        _name.TextChanged += _ => Refresh();
        _name.TextSubmitted += _ => Delete();
        _status = Txt(box, "", 60, 420, W - 120, 60, 22, "e8cf97", align: Center, wrap: true);
        _delete = Btn(box, "Delete Forever", 60, H - 106, 300, 68, Delete, size: 26);
        _delete.Name = "DeleteForever";
        _keep = Btn(box, "Keep Character", W - 380, H - 106, 320, 68, Close, true, 26);
        _keep.Name = "KeepCharacter";
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(.85f * TitleArt.Scale(Size), Math.Min((Size.X - 40) / W, (Size.Y - 40) / H));
            box.Position = (Size - box.Size * box.Scale) / 2;
        }
        Resized += Arrange;
        Refresh();
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _name.GrabFocus();
    }

    private bool Matches => _name.Text.Trim().Equals(Save.Draft.Name, StringComparison.OrdinalIgnoreCase);

    private void Refresh()
    {
        _delete.Disabled = _busy || !Matches;
        _keep.Disabled = _busy;
        _name.Editable = !_busy;
    }

    private void Delete()
    {
        if (_busy || !Matches) return;
        _busy = true;
        _status.Text = "Deleting…";
        Refresh();
        Confirmed?.Invoke();
    }

    /// <summary>The character is still there, for this reason.</summary>
    internal void Fail(string why)
    {
        _busy = false;
        _status.Text = why;
        Refresh();
    }

    private void Close()
    {
        if (!_busy) Closed?.Invoke();
    }

    // Character select behind this must not see any key.
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        GetViewport().SetInputAsHandled();
        if (@event is InputEventKey { Pressed: true, Keycode: Key.Escape }) Close();
    }
}
