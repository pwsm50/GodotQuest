using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Opens every list to pick from with the mouse, and looks at toggles, sliders and scroll bars. For the lists: its text must be as large as that of its field, it must lie on the screen, and
/// a click must choose. CAMP_CHECK_DROPDOWNS_ONLY=1 with --self-test. With a display it takes a picture of each.
/// </summary>
internal static class DropdownChecks
{
    internal static async Task<bool> Run(WorldSession world, string assets, Func<string, Task> capture)
    {
        int wrong = 0;
        void Check(bool ok, string name) { GD.Print($"DROPDOWNS {(ok ? "ok" : "ISSUE")} {name}"); if (!ok) wrong++; }
        var game = world.Gameplay!;
        var view = game.GetViewport();
        async Task Frames(int n = 4) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Click(Vector2 at)
        {
            view.PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at }, true);
            await Frames(2);
            foreach (bool down in new[] { true, false })
            {
                view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down }, true);
                await Frames(2);
            }
        }
        static IEnumerable<T> All<T>(Node from) where T : Node
            => from.GetChildren().SelectMany(child => (child is T one ? new[] { one } : []).Concat(All<T>(child)));

        // The rows of the loot window and the page for new characters exist only when needed.
        game.Loot.SetRule("bone_chips", LootRule.Loot);
        game.LootPanel.Open(true);
        var front = new CanvasLayer { Name = "Creation", Layer = 90, Visible = false };
        game.AddChild(front);
        var creation = new CharacterCreationPage([], assets);
        front.AddChild(creation);
        creation.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        // The windows of a server and of debug mode, only for their looks.
        var market = new BazaarWindow(game.Sheet, game.Character, () => 0);
        var icons = new IconPickerUI();
        var debug = new DebugWindow(world, CampCheckApp.CreateDefaultDraft(), [], (_, _) => 0);
        Node[] extra = [market, icons, debug];
        foreach (var window in extra) game.AddChild(window);
        await Frames(30);
        game.LootPanel.Close();

        var root = game.GetTree().Root;
        Check(All<OptionButton>(root).All(list => list is Dropdown), "every list to pick from is a Dropdown");
        var lists = All<Dropdown>(root).ToArray();
        GD.Print($"DROPDOWNS found {lists.Length}");
        var layers = All<CanvasLayer>(root).Where(l => l.Visible).ToArray();
        foreach (var layer in layers) layer.Hide();
        view.Disable3D = true; // Nothing of the world is needed, and it is slow to draw without a graphics card.
        int number = 0;
        bool looted = false;
        foreach (var list in lists)
        {
            // One row of the loot window stands for all.
            bool loot = game.LootPanel.IsAncestorOf(list);
            if (loot && looted) continue;
            looted |= loot;
            // Everything it lies in comes to the screen, whatever opens it in the game.
            var opened = new List<Node>();
            var covered = new List<Control>();
            string window = "";
            ScrollContainer? around = null;
            for (Node? at = list; at != null; at = at.GetParent())
            {
                if (at is CanvasLayer layer) { window = layer.Name.ToString().StartsWith('@') ? layer.GetType().Name : layer.Name; if (!layer.Visible) { layer.Show(); opened.Add(at); } }
                else if (at is Control { Visible: false } part)
                {
                    // The other pages of the same window would lie over it.
                    foreach (var page in part.GetParent().GetChildren().OfType<Control>().Where(c => c.Visible && c.GetType() == part.GetType())) { page.Hide(); covered.Add(page); }
                    part.Show();
                    opened.Add(at);
                }
                if (at is TabContainer tabs) for (int i = 0; i < tabs.GetTabCount(); i++) if (tabs.GetTabControl(i).IsAncestorOf(list)) tabs.CurrentTab = i;
                if (at is ScrollContainer scroll) around = scroll;
            }
            await Frames();
            around?.EnsureControlVisible(list);
            await Frames(2);
            bool samples = list.ItemCount == 0;
            if (samples) foreach (string sample in new[] { "Sample one", "Sample two" }) list.AddItem(sample);
            string name = $"{window} {++number}";
            var popup = list.GetPopup();
            var field = list.GetGlobalRect();
            await Click(field.GetCenter());
            if (!popup.Visible && (game.GuildPanel.IsAncestorOf(list) || market.IsAncestorOf(list))) GD.Print($"DROPDOWNS      {name} needs a server");
            else if (!popup.Visible) Check(false, name + " opens with a click");
            else
            {
                float scale = list.GetGlobalTransformWithCanvas().Scale.Y, text = list.GetThemeFontSize("font_size") * scale;
                var area = new Rect2(popup.Position, popup.Size);
                float drawn = popup.GetThemeFontSize("font_size") * popup.ContentScaleFactor;
                Check(Math.Abs(drawn - text) < 1, $"{name}: text {drawn:0.0}, field {text:0.0}");
                Check(new Rect2(Vector2.Zero, view.GetVisibleRect().Size).Grow(1).Encloses(area), $"{name}: on the screen, {area}");
                int item = Enumerable.Range(0, list.ItemCount).LastOrDefault(i => !list.IsItemDisabled(i));
                popup.SetFocusedItem(Math.Min(1, list.ItemCount - 1));
                await capture($"dropdown-{number}-{window}");
                if (!samples && area.Size.Y < view.GetVisibleRect().Size.Y * .9f)
                {
                    long chosen = -1;
                    void Chosen(long index) => chosen = index;
                    list.ItemSelected += Chosen;
                    // The last one lies at the bottom of the list, unless it is closed to choice.
                    var panel = (StyleBoxFlat)popup.GetThemeStylebox("panel");
                    var inner = area.Grow(-(panel.ShadowSize + panel.ContentMarginTop) * scale);
                    float row = inner.Size.Y / list.ItemCount;
                    await Click(new Vector2(inner.GetCenter().X, inner.Position.Y + row * (item + .5f)));
                    if (GodotObject.IsInstanceValid(list)) list.ItemSelected -= Chosen;
                    Check(chosen == item || list.ItemCount == 1 || !list.AllowReselect && list.Selected == item, $"{name}: a click chooses {item}, got {chosen}");
                }
                if (GodotObject.IsInstanceValid(popup)) popup.Hide();
            }
            await Frames(2);
            foreach (var part in opened.Where(GodotObject.IsInstanceValid))
                if (part is CanvasLayer l) l.Hide(); else ((Control)part).Hide();
            foreach (var page in covered.Where(GodotObject.IsInstanceValid)) page.Show();
        }
        foreach (var layer in layers) layer.Show();
        front.QueueFree();
        foreach (var window in extra) window.QueueFree();
        view.Disable3D = false;

        // Toggles, sliders and scroll bars.
        foreach (string tab in new[] { "graphics", "audio", "gameplay", "controls" })
        {
            game.Escape.OpenOptions();
            game.Escape.SelectTab(tab);
            await Frames();
            await capture("controls-" + tab);
        }
        game.Escape.Close();
        game.SpellBook.Open();
        game.LootPanel.Open(true);
        await Frames(10);
        var bars = All<ScrollContainer>(game).Where(s => s.IsVisibleInTree() && s.GetVScrollBar().Visible).ToArray();
        Check(bars.Length > 0 && bars.All(s => s.GetVScrollBar().Size.X == Folio.BarWide), $"{bars.Length} long lists show a scroll bar");
        await capture("controls-lists");
        game.SpellBook.Close();
        game.LootPanel.Close();

        // The menu of a chat window and the one that Godot makes for a text field.
        var menu = game.Chat.MenuForTest;
        var input = new LineEdit { Position = new(1500, 500), Size = new(300, 50), Text = "Copy me" };
        world.Hud.AddChild(input);
        var own = input.GetMenu();
        own.Popup(new Rect2I(1500, 560, 0, 0));
        await Frames();
        Check(own.GetThemeColor("font_hover_color") == new Color(Folio.Gold), "the menu of a text field has the look too");
        await capture("dropdown-text-field");
        own.Hide();
        game.Chat.OpenFiltersForTest();
        await Frames();
        Check(menu.Visible && menu.GetThemeFontSize("font_size") == 15, "the menu of the chat has the look too");
        await capture("dropdown-chat");
        menu.Hide();
        input.QueueFree();
        GD.Print($"DROPDOWNS finished, {wrong} issues");
        return wrong == 0;
    }
}
