using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>One page of a book or note at a time. The arrows and the mouse wheel turn it.</summary>
internal sealed partial class BookWindow : CanvasLayer
{
    private const int Wide = 860, High = 1080, Side = 60, Top = 130, TextHigh = 800, Letters = 29;
    private const string Paper = "dccba2", Edge = "7b6238", Writing = "2a2013", Faded = "7a6844";
    private readonly Label _name, _text, _number;
    private readonly Button _back, _on;
    private int _page;

    internal string TextForTest => _text.Text;
    internal int PageForTest => _page;
    internal int PagesForTest => Pages;
    internal string NameForTest => _name.Text;
    internal Button NextForTest => _on;
    internal Button BackForTest => _back;

    internal BookWindow()
    {
        Layer = 25;
        var root = Root(this, "BookRoot");
        var p = Box(root, 0, 0, Wide, High, Paper, Edge, 10);
        p.MouseFilter = Control.MouseFilterEnum.Stop;
        _ = new FloatingPanel(root, p, "BookRoot", .7f, new Vector2(.5f, .4f));
        _name = Txt(p, "", Side, 28, Wide - 2 * Side - 70, 64, 32, Writing, true, wrap: true);
        Btn(p, "×", Wide - 88, 24, 60, 52, Hide, size: 30);
        Rule(p, Side, 108, Wide - 2 * Side);
        _text = Txt(p, "", Side, Top, Wide - 2 * Side, TextHigh, Letters, Writing, wrap: true);
        _text.VerticalAlignment = VerticalAlignment.Top;
        _text.AddThemeFontOverride("font", Typeface(true, false, 0));
        _text.RemoveThemeColorOverride("font_shadow_color");
        _name.RemoveThemeColorOverride("font_shadow_color");
        _back = Btn(p, "‹", Side, High - 86, 80, 56, () => Turn(-1), size: 34);
        _on = Btn(p, "›", Wide - Side - 80, High - 86, 80, 56, () => Turn(1), size: 34);
        _number = Txt(p, "", Side + 90, High - 86, Wide - 2 * Side - 180, 56, 22, Faded, align: Center);
        p.GuiInput += e =>
        {
            if (e is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown } wheel) return;
            Turn(wheel.ButtonIndex == MouseButton.WheelDown ? 1 : -1);
            p.AcceptEvent();
        };
        Hide();
    }

    private int LinesPerPage => Math.Max(1, (int)((TextHigh + _text.GetThemeConstant("line_spacing")) / (_text.GetLineHeight() + _text.GetThemeConstant("line_spacing"))));
    private int Pages => Math.Max(1, (_text.GetLineCount() + LinesPerPage - 1) / LinesPerPage);

    internal void Read(ItemDef item, string text)
    {
        (_name.Text, _text.Text) = (item.Name, text);
        _page = 0;
        Turn(0);
        Show();
    }

    private void Turn(int by)
    {
        int pages = Pages, lines = LinesPerPage;
        _page = Math.Clamp(_page + by, 0, pages - 1);
        _text.LinesSkipped = _page * lines;
        _text.MaxLinesVisible = lines;
        _back.Disabled = _page == 0;
        _on.Disabled = _page == pages - 1;
        _back.Visible = _on.Visible = pages > 1;
        _number.Text = pages > 1 ? $"{_page + 1} / {pages}" : "";
    }
}
