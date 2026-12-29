using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The list of commands and names that fit what is being typed, in the chat and in the macro editor.</summary>
internal sealed class SuggestionList
{
    private const int High=28,Edge=6;
    private readonly Control _root;
    private readonly Panel _box;
    private readonly List<Label> _rows=new();
    private readonly List<string> _matches=new();
    private int _selected,_first;
    private Rect2 _line;
    private bool _above;
    private int _wide;
    internal int Count=>_matches.Count;
    internal bool Visible=>_box.Visible;
    internal string Chosen=>_matches[_selected];
    /// <summary>The player has gone down the list.</summary>
    internal bool Moved=>_selected>0;
    internal Rect2 BoxForTest=>_box.GetGlobalRect();
    internal bool Covers(Vector2 spot)=>_box.GetGlobalRect().HasPoint(spot);

    /// <param name="root">Covers the whole screen, as the list may reach beyond the window it belongs to.</param>
    internal SuggestionList(Control root)
    {
        _root=root;
        _box=Box(root,0,0,360,224,"0d1018fc","856b39",11);
        _box.ZIndex=50;
        for(int i=0;i<7;i++)
        {
            var row=Txt(_box,"",9,Edge+i*High,340,High,14,White);
            row.ClipText=true;
            _rows.Add(row);
        }
        _box.Hide();
    }

    /// <param name="line">Where the text is on screen. The list keeps clear of it.</param>
    internal void Show(IEnumerable<string> matches,Rect2 line,bool above,float scale=1,int wide=370)
    {
        _matches.Clear();
        _matches.AddRange(matches);
        _selected=_first=0;
        _line=line;
        _above=above;
        _box.Scale=Vector2.One*scale;
        _wide=wide;
        Paint();
    }

    internal void Hide()
    {
        _matches.Clear();
        _selected=_first=0;
        _box.Hide();
    }

    /// <summary>The text asks for a name, and does not say clearly enough which.</summary>
    internal bool Unfinished(string text)=>ChatUI.Lookup(text) is var (_,list,name) && (Moved || !list.CanResolve(name));

    private void Paint()
    {
        if(_matches.Count==0) { _box.Hide(); return; }
        int count=Math.Min(_rows.Count,_matches.Count);
        _first=Math.Clamp(_first,_selected-count+1,_selected);
        _first=Math.Clamp(_first,0,_matches.Count-count);
        _box.Size=new(Math.Min(_wide,_root.Size.X/_box.Scale.X),2*Edge+count*High);
        var size=_box.Size*_box.Scale;
        float over=_line.Position.Y-size.Y-5,under=_line.End.Y+5;
        bool above=_above ? over>0 : under+size.Y>_root.Size.Y && over>0;
        _box.Position=new Vector2(_line.Position.X,above ? over : under).Clamp(Vector2.Zero,(_root.Size-size).Max(Vector2.Zero));
        for(int i=0;i<_rows.Count;i++)
        {
            var row=_rows[i];
            row.Visible=i<count;
            if(!row.Visible) continue;
            row.Size=new(_box.Size.X-30,High);
            bool active=_first+i==_selected;
            string c=_matches[_first+i];
            // The rows are narrow, so a list of names leaves out the command.
            row.Text=(active?"  ›  ":"     ")+(ChatUI.Lookup(c)?.Name ?? c)+"     "+ChatUI.Hint(c);
            row.AddThemeColorOverride("font_color",new Color(active ? Gold : White));
            row.AddThemeStyleboxOverride("normal",Style(active?"30291f":"00000000","00000000",6,0));
        }
        _box.Show();
    }

    /// <summary>Keys and clicks that belong to the list. True when it used them.</summary>
    /// <param name="enter">Whether Enter takes the highlighted entry now.</param>
    /// <param name="chosen">The player took the highlighted entry.</param>
    internal bool Input(InputEvent e,bool enter,out bool chosen)
    {
        chosen=false;
        if(!Visible) return false;
        int change=0;
        if(e is InputEventKey {Pressed:true} k)
        {
            if(k.Keycode==Key.Tab || enter && k.Keycode is (Key.Enter or Key.KpEnter)) return chosen=true;
            change=k.Keycode switch { Key.Down=>1,Key.Up=>-1,Key.Pagedown=>7,Key.Pageup=>-7,_=>0 };
        }
        if(e is InputEventMouseButton {Pressed:true} m && Covers(m.Position))
        {
            if(m.ButtonIndex==MouseButton.Left)
            {
                _selected=Math.Clamp(_first+(int)(((m.Position.Y-_box.Position.Y)/_box.Scale.Y-Edge)/High),0,_matches.Count-1);
                return chosen=true;
            }
            change=m.ButtonIndex switch { MouseButton.WheelUp=>-1,MouseButton.WheelDown=>1,_=>0 };
        }
        if(change==0) return false;
        _selected=Math.Clamp(_selected+change,0,_matches.Count-1);
        Paint();
        return true;
    }
}
