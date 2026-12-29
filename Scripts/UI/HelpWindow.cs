using CampCheck.Game;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>First steps, all keys as they are set now, and all chat commands.</summary>
internal sealed partial class HelpWindow : CanvasLayer
{
    private const int Wide = 1320, High = 1120;
    internal enum Page { Steps, Keys, Commands }
    private readonly Button[] _tabs;
    private readonly ScrollContainer _scroll;
    private readonly VBoxContainer _list;
    private Page _page;
    internal IEnumerable<string> RowsForTest => _list.GetChildren().Select(row => string.Join(" ", row.GetChildren().OfType<Label>().Select(l => l.Text)));

    internal HelpWindow()
    {
        Layer = 24;
        var root = Root(this, "HelpWindow");
        var p = Window(root, Wide, High, "HELP", "How to play", "book", Hide, out var badge, out _, "Change keys with Escape, Controls");
        // Nothing to count here.
        badge.GetParent<Control>().GetChild<Control>(badge.GetIndex() - 1).Hide();
        _tabs = [Btn(p, "First steps", 48, 184, 220, 58, () => Open(Page.Steps), size: 23), Btn(p, "Keys", 278, 184, 220, 58, () => Open(Page.Keys), size: 23), Btn(p, "Commands", 508, 184, 220, 58, () => Open(Page.Commands), size: 23)];
        _scroll = Scroll(p, 48, 262, Wide - 96, High - 262 - 96, out _list);
        Hide();
    }

    // A key can be changed while the window is open. Not before it is in the scene: one that was loaded ahead may never get there.
    public override void _EnterTree() => KeyBindings.Changed += Refresh;
    public override void _ExitTree() => KeyBindings.Changed -= Refresh;

    internal void Toggle() { if (Visible) Hide(); else Open(_page); }

    internal void Open(Page page)
    {
        _page = page;
        for (int i = 0; i < _tabs.Length; i++) Mark(_tabs[i], i == (int)page);
        Show();
        Refresh();
        _scroll.ScrollVertical = 0;
    }

    private void Refresh()
    {
        if (!Visible) return;
        Clear(_list);
        switch (_page)
        {
            case Page.Steps:
                foreach (var (title, text) in Steps()) Row(title, text, 230, title: true);
                break;
            case Page.Keys:
                foreach (var group in KeyBindings.All.GroupBy(e => e.Group))
                {
                    Heading(group.Key);
                    foreach (var e in group)
                        Row(string.Join("  or  ", Enumerable.Range(0, KeyBindings.Choices).Select(i => KeyBindings.Get(e.Action, i)).Where(c => !c.IsNone).Select(c => c.Label).DefaultIfEmpty("—")), e.Name, 330);
                }
                Heading("Mouse");
                Row("Left click", "Target, open a door, pick up", 330);
                Row("Right click", "Loot a corpse, trade with a merchant, train with a guild master", 330);
                Row("Hold left", "Look around", 330);
                Row("Hold right", "Turn the character", 330);
                Row("Alt + left click", "Link an item in the chat", 330);
                Row("Wheel", "Zoom, all the way in for first person", 330);
                break;
            default:
                Heading("In the chat");
                foreach (var (command, hint) in ChatUI.CommandList) Row(command, hint, 330);
                Heading("Gestures, at your target if you have one");
                Row("", string.Join("  ", CampCheck.Game.Social.Emotes.Names.Select(n => "/" + n)), 0);
                break;
        }
    }

    private void Heading(string text)
    {
        var row = new Control { CustomMinimumSize = new(0, 52), MouseFilter = Control.MouseFilterEnum.Ignore };
        _list.AddChild(row);
        Section(row, text, 6, 12, Wide - 130);
    }

    private void Row(string left, string right, int at, bool title = false)
    {
        int wide = Wide - 130 - at;
        // Long texts take as many lines as they need.
        int lines = Math.Max(1, Typeface(false, false, 0).GetMultilineStringSize(right, HorizontalAlignment.Left, wide - 24, 22).Y is var high ? (int)MathF.Ceiling(high / 30f) : 1);
        var row = new Panel { CustomMinimumSize = new(0, lines * 32 + 16), MouseFilter = Control.MouseFilterEnum.Pass };
        row.AddThemeStyleboxOverride("panel", Style("ffffff06", "ffffff00"));
        _list.AddChild(row);
        if (left != "") Txt(row, left, 18, 8, at - 24, 32, title ? 24 : 22, Gold, title);
        Txt(row, right, at + 18, 8, wide - 24, lines * 32, 22, wrap: true);
    }

    private static (string Title, string Text)[] Steps()
    {
        static string K(GameAction action) => KeyBindings.Name(action);
        return
        [
            ("Moving", $"{K(GameAction.MoveForward)} and {K(GameAction.MoveBack)} walk, {K(GameAction.TurnLeft)} and {K(GameAction.TurnRight)} turn, {K(GameAction.Jump)} jumps. Hold the right mouse button to steer with the mouse, and turn the wheel to zoom. {K(GameAction.WorldMap)} opens the map."),
            ("Guild master", $"New characters start beside their guild master. Right-click one of your class to train skills. Right-click merchants to buy and sell. {K(GameAction.Talk)} talks to your target, and what people ask of you is kept in the journal ({K(GameAction.Journal)})."),
            ("Spells", $"Up to level {Game.Characters.CharacterState.AutoGrantMaxLevel} you learn your spells and songs by yourself. Later ones come from scrolls: right-click one in your bags and press Scribe. Drag spells from the spell book ({K(GameAction.SpellBook)}) onto a hotbar. {K(GameAction.Slot1)} to {K(GameAction.Slot12)} use the first hotbar."),
            ("Fighting", $"Click a creature or press {K(GameAction.NextTarget)}. Type /con to see how it regards you and how strong it is, then press {K(GameAction.Attack)} to attack. Start with creatures of your own level or below. Friends of a creature may come to help it."),
            ("Resting", $"{K(GameAction.Sit)} sits down, which brings health back faster. Mana comes back just as fast while you stand. Keep food and drink in your bags; you eat and drink by yourself."),
            ("Loot and gear", $"Right-click a corpse to loot it. {K(GameAction.CharacterSheet)} opens your character and inventory, {K(GameAction.Bags)} all your bags. Click an item to pick it up and click a slot to put it there. Shift-click puts gear on. Shift and the mouse wheel over a stack take one after another, or put them back. Right-click an item for a window with all about it and a button to use it."),
            ("Dying", "You wake at your bind point, and what you had lies on your corpse. Go back for it. If you cannot find it, type /corpse. You lose no level, but the next experience comes slower for a while."),
            ("Groups", $"Target a player and type /invite. {K(GameAction.TargetGroup1)} to {K(GameAction.TargetGroup5)} target the others in your group, {K(GameAction.TargetSelf)} yourself. {K(GameAction.Chat)} opens the chat: /g speaks to the group, /tell to one player."),
            ("Your screen", $"{K(GameAction.EditInterface)} lets you arrange the interface. Escape has the settings for picture, sound and keys."),
        ];
    }
}
