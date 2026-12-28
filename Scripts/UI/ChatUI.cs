using Godot;
using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Items;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal enum ChatKind { Say, Emote, Shout, Ooc, Auction, Group, Guild, Tell, Combat, Loot, Quest, System, Reports, Raid, General, Yell, Channel }

internal partial class ChatUI : CanvasLayer
{
    private static readonly string[] ColorsByKind = ["eee8da","e3b9ee","ff9382","99d7fc","fdc16c","85e3da","95db86","eda5ff","e7ad98","ffe098","b1d995","b9c6db","ffe398","caa3ff","a8e0c8","ff6f5e","c8b6e6"];
    private const string LinkColor="ff9df5";
    private static readonly ChatKind[] Kinds = Enum.GetValues<ChatKind>();
    private sealed class Layout
    {
        public string Title { get; set; } = "General";
        public int X { get; set; } = 15;
        public int Y { get; set; }
        public int W { get; set; } = 440;
        public int H { get; set; } = 220;
        public int Mask { get; set; } = (1 << Kinds.Length)-1;
        public ChatKind Send { get; set; }
        /// <summary>The channel, when messages go to one that a player has named.</summary>
        public string Room { get; set; } = "";
        /// <summary>How many kinds of chat there were when this was written. Newer ones join in where shouts are shown.</summary>
        public int Known { get; set; }
        public bool Locked { get; set; }
        public bool Times { get; set; } = true;
        /// <summary>For each shape of screen. X, Y, W and H are from before there were several.</summary>
        public List<ScreenPlace>? Places { get; set; }
    }
    private sealed class Pane(Layout layout)
    {
        public readonly Layout Data = layout;
        public Panel Panel = null!;
        public RichTextLabel Feed = null!;
        public LineEdit Input = null!;
        public Button Channel = null!;
        public Label Heading = null!;
        public int History;
        public string Draft = "";
        public long Cleared;
        public Action<Vector2?,Vector2> Place = null!;
        public ScreenPlaces Places = null!;
        public bool Accepts(ChatKind kind) => (Data.Mask & (1 << (int)kind)) != 0;
    }
    private sealed record Line(long Seq, DateTimeOffset Time, ChatKind Kind, string Text);
    private readonly List<Pane> _panes = new();
    private readonly Queue<Line> _lines = new();
    private readonly List<string> _history = new();
    private long _seq;
    private Pane _active = null!;
    private Control _root = null!;
    private readonly PopupMenu _menu = new() { HideOnCheckableItemSelection=false };
    private string? _file;
    private Action<int>? _choose;
    internal event Action<string,ChatKind>? Submitted;
    private int _textSize = GameSettings.DefaultChatTextSize;
    /// <summary>The line to type in grows with the text.</summary>
    private int LineHigh => Math.Max(29,_textSize+15);
    /// <summary>For the text of all chat windows, from the settings.</summary>
    internal int TextSize
    {
        get => _textSize;
        set
        {
            if (_textSize==value) return;
            _textSize=value;
            foreach (var p in _panes) { Letter(p); Fit(p); }
        }
    }
    private void Letter(Pane p)
    {
        p.Feed.AddThemeFontSizeOverride("normal_font_size",_textSize);
        p.Input.AddThemeFontSizeOverride("font_size",_textSize);
    }
    /// <summary>The names of the player's own channels, by number.</summary>
    internal Func<string[]>? Rooms;
    /// <summary>The description of an item that somebody has linked.</summary>
    internal Func<string,Card[]>? CardsOf;
    internal int WindowCount => _panes.Count;
    internal IReadOnlyList<Panel> PanelsForTest => _panes.Select(p=>p.Panel).ToArray();

    public override void _Ready()
    {
        Layer = 12;
        _root = Root(this,"Chat");
        MakeSuggestions();
        AddChild(_menu);
        _menu.AddThemeStyleboxOverride("panel",Style("101219","77603a",10,1));
        _menu.AddThemeColorOverride("font_color",new Color(Gold));
        _menu.AddThemeFontSizeOverride("font_size",15);
        _menu.IdPressed += id => _choose?.Invoke((int)id);
        _root.Resized += () => { foreach (var p in _panes) Fit(p); };
        NewWindow();
    }

    internal void LoadLayout(string path)
    {
        _file = path;
        if (!File.Exists(path)) return;
        try
        {
            var layouts = JsonSerializer.Deserialize<List<Layout>>(File.ReadAllText(path));
            if (layouts == null || layouts.Count == 0 || layouts.Any(d => d == null || d.Send < ChatKind.Say || !MaySend(d.Send))) return;
            foreach (var p in _panes) { p.Panel.Hide(); p.Panel.QueueFree(); }
            _panes.Clear();
            foreach (var d in layouts) { 
                if(d.Mask==(1<<(int)ChatKind.Raid)-1) d.Mask|=1<<(int)ChatKind.Raid;
                if((d.Mask & 1<<(int)ChatKind.Shout)!=0) foreach(var kind in Kinds.Where(k=>k>ChatKind.Raid && (int)k>=d.Known)) d.Mask|=1<<(int)kind;
                Create(d);
            }
            _active = _panes[0];
        }
        catch (Exception ex) { GD.PushWarning("Chat layout load failed: "+ex.Message); }
    }

    private void Save()
    {
        if (_file == null) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
            foreach (var p in _panes) p.Data.Known=Kinds.Length;
            File.WriteAllText(_file,JsonSerializer.Serialize(_panes.Select(p=>p.Data)));
        }
        catch (Exception ex) { GD.PushWarning("Chat layout save failed: "+ex.Message); }
    }

    internal void NewWindow(string title = "")
    {
        int i = _panes.Count;
        Create(new Layout { Title=title.Length>0 ? title : i==0 ? "General" : "Chat "+(i+1),
            Places=[Placed(new(15+25*i,_root.Size.Y-240-i*55),new(440,220),_root.Size)] });
        Save();
    }

    private static ScreenPlace Placed(Vector2 at,Vector2 size,Vector2 screen)
    {
        var part=(at/(screen-size).Max(Vector2.One)).Clamp(Vector2.Zero,Vector2.One);
        return new() { ScreenWide=screen.X, ScreenHigh=screen.Y, X=part.X, Y=part.Y, Width=size.X, Height=size.Y };
    }

    private void Create(Layout d)
    {
        if (d.Places is not {Count:>0})
        {
            // Wide screens are 1440 high in the game's units. A window further down was put there on this one.
            var screen=d.Y+d.H>1441 ? _root.Size : ScreenPlaces.Usual;
            d.Places=[Placed(new(d.X,d.Y),new(d.W,d.H),screen)];
        }
        var p = new Pane(d);
        _panes.Add(p);
        _active = p;
        var panel = p.Panel = Box(_root,0,0,440,220,"0c0e16e8","77603a",12);
        panel.MouseFilter = Control.MouseFilterEnum.Stop;
        panel.ClipContents = true;
        p.Heading = Txt(panel,d.Title,14,2,220,29,16,Gold,true);
        p.Heading.ClipText = true;
        var add = Btn(panel,"+",0,4,28,24,()=>NewWindow(),size:17);
        add.TooltipText = "New chat window";
        var options = Btn(panel,"Filters",0,4,66,24,()=>Menu(p,false),size:13);
        options.TooltipText = "Channels and window settings";
        p.Feed = At(panel,new RichTextLabel { ScrollFollowing=true, SelectionEnabled=true,
            BbcodeEnabled=false, ContextMenuEnabled=false, MouseFilter=Control.MouseFilterEnum.Pass },10,33,420,140);
        p.Feed.AddThemeConstantOverride("line_separation",2);
        p.Feed.MetaUnderlined=false;
        ItemSight? link=null;
        p.Feed.MetaHoverStarted += meta => { if (CardsOf?.Invoke(meta.AsString()) is { } cards) { link=cards.FirstOrDefault()?.Sight; HoverCard.Show(p.Feed,cards); } };
        p.Feed.MetaHoverEnded += _ => { link=null; HoverCard.Hide(p.Feed); };
        p.Feed.GuiInput += e =>
        {
            if (link==null || e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right}) return;
            p.Feed.AcceptEvent();
            HoverCard.Hide(p.Feed);
            HoverCard.Opened?.Invoke(link);
        };
        p.Channel = Btn(panel,d.Send==ChatKind.Channel ? d.Room : d.Send.ToString(),10,0,68,29,()=>Menu(p,true),true,13);
        p.Input = At(panel,new LineEdit { MaxLength=500, PlaceholderText=$"{KeyBindings.Name(GameAction.Chat)} to chat  ·  /help" },84,0,300,29);
        Field(p.Input);
        Letter(p);
        p.Input.FocusEntered += () => { Activate(p); p.History=_history.Count; };
        p.Input.TextChanged += Suggest;
        p.Input.FocusExited += () => _suggest.Hide();
        p.Input.TextSubmitted += text =>
        {
            p.Input.Clear();
            p.Input.ReleaseFocus();
            text = text.Trim();
            if (text.Length==0) return;
            if (_history.Count==0 || _history[^1]!=text) _history.Add(text);
            if (_history.Count>100) _history.RemoveAt(0);
            if (d.Send==ChatKind.Channel && !text.StartsWith('/')) text=$"/{Array.IndexOf(Rooms?.Invoke() ?? [],d.Room)+1} {text}";
            Submitted?.Invoke(text,d.Send);
        };
        panel.GuiInput += e =>
        {
            if (e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right})
            { Menu(p,false); panel.AcceptEvent(); }
        };
        p.Places = new(_root,panel,d.Places,()=>new(p.Places.Current.Width,p.Places.Current.Height),true);
        void Place(Vector2? point,Vector2 size,bool live=false)
        {
            panel.Size=live ? size : WindowGesture.GridSize(_root,size.Max(new Vector2(285,140)));
            panel.Position=live ? point!.Value : WindowGesture.GridPosition(_root,panel.Size,point ?? p.Places.Position(panel.Size));
            float w=panel.Size.X,h=panel.Size.Y;
            add.Position=new(w-108,4);
            options.Position=new(w-75,4);
            p.Heading.Size=new(w-128,29);
            p.Feed.Size=new(w-20,h-49-LineHigh);
            p.Channel.Position=new(10,h-9-LineHigh);
            p.Channel.Size=new(68,LineHigh);
            p.Input.Position=new(84,h-9-LineHigh);
            p.Input.Size=new(w-94,LineHigh);
        }
        var drag = new WindowGesture { Locked=()=>d.Locked, Changed=(pos,_)=>Place(pos,panel.Size),
            Reflow=(corner,dir,start,delta)=>{
                var room=new Vector2(dir.X<0 ? corner.X : _root.Size.X-corner.X,dir.Y<0 ? corner.Y : _root.Size.Y-corner.Y);
                var size=(start+delta).Max(new Vector2(285,140)).Min(room);
                Place(corner-size*(-dir).Max(Vector2.Zero),size,true);
            },
            Finished=()=>{
                Place(panel.Position,panel.Size);
                var place=p.Places.Edit();
                (place.Width,place.Height)=(panel.Size.X,panel.Size.Y);
                p.Places.MoveTo(panel.Position,panel.Size);
                Save();
            }};
        drag.Bind(panel);
        p.Place = (point,size)=>Place(point,size);
        Fit(p);
        Replay(p);
    }

    private static void Fit(Pane p) => p.Place(null,new(p.Places.Current.Width,p.Places.Current.Height));

    private void Activate(Pane p)
    {
        _active=p;
        p.Panel.MoveToFront();
    }

    private static bool MaySend(ChatKind kind)=>kind<=ChatKind.Tell || kind is ChatKind.Raid or ChatKind.General or ChatKind.Channel;

    private void Menu(Pane p,bool send)
    {
        Activate(p);
        _menu.Clear();
        var d=p.Data;
        void Check(string title,int id,bool on)
        {
            _menu.AddCheckItem(title,id);
            _menu.SetItemChecked(_menu.ItemCount-1,on);
        }
        foreach (var kind in Kinds)
        {
            if (send && (kind==ChatKind.Channel || !MaySend(kind))) continue;
            if (send) _menu.AddItem(kind.ToString(),(int)kind);
            else Check(kind.ToString(),(int)kind,p.Accepts(kind));
        }
        string[] rooms=send ? Rooms?.Invoke() ?? [] : [];
        for (int i=0;i<rooms.Length;i++) _menu.AddItem($"{i+1}  {rooms[i]}",200+i);
        if (!send)
        {
            _menu.AddSeparator();
            Check("Show timestamps",100,d.Times);
            Check("Lock window",101,d.Locked);
            _menu.AddItem("New window",102);
            _menu.AddItem("Close window",103);
            _menu.SetItemDisabled(_menu.ItemCount-1,_panes.Count==1);
        }
        _choose=id=>{
            if (send)
            {
                d.Send=id>=200 ? ChatKind.Channel : (ChatKind)id;
                d.Room=id>=200 ? rooms[id-200] : "";
                p.Channel.Text=id>=200 ? d.Room : d.Send.ToString();
                d.Mask|=1<<(int)d.Send;
                p.Input.GrabFocus();
            }
            else if (id==102) { NewWindow(); return; }
            else if (id==103 && _panes.Count>1)
            {
                _panes.Remove(p); p.Panel.Hide(); p.Panel.QueueFree(); _active=_panes[0];
                Save(); return;
            }
            else
            {
                if (id==100) d.Times=!d.Times;
                else if (id==101) d.Locked=!d.Locked;
                else d.Mask ^= 1<<id;
                int index=_menu.GetItemIndex(id);
                _menu.SetItemChecked(index,!_menu.IsItemChecked(index));
            }
            Replay(p); Save();
        };
        _menu.ResetSize();
        _menu.Popup(new Rect2I((Vector2I)_root.GetGlobalMousePosition(),Vector2I.Zero));
    }

    internal void Rename(string name)
    {
        _active.Heading.Text=_active.Data.Title=name;
        Save();
    }
    internal void ClearView() { _active.Cleared=_seq; _active.Feed.Clear(); }

    internal IEnumerable<string> Texts => _lines.Select(l => l.Text);

    internal void Write(ChatKind kind,string text,DateTimeOffset time)
    {
        var line=new Line(++_seq,time,kind,text);
        _lines.Enqueue(line);
        if (_lines.Count>550) { while (_lines.Count>500) _lines.Dequeue(); foreach (var p in _panes) Replay(p); return; }
        foreach (var p in _panes) Render(p,line);
    }
    private void Replay(Pane p)
    {
        p.Feed.Clear();
        foreach (var line in _lines) Render(p,line);
    }
    private static void Render(Pane p,Line line)
    {
        if (!p.Accepts(line.Kind) || line.Seq<=p.Cleared) return;
        if (p.Data.Times)
        {
            p.Feed.PushColor(new Color(Muted));
            p.Feed.AddText(line.Time.ToString("HH:mm")+"  ");
            p.Feed.Pop();
        }
        p.Feed.PushColor(new Color(ColorsByKind[(int)line.Kind]));
        p.Feed.AddText($"[{line.Kind}] ");
        foreach (var (text,id) in ItemLinks.Pieces(line.Text))
        {
            if (id==null) { p.Feed.AddText(text); continue; }
            p.Feed.PushMeta(id);
            p.Feed.PushColor(new Color(LinkColor));
            p.Feed.AddText(text);
            p.Feed.Pop();
            p.Feed.Pop();
        }
        p.Feed.AddText("\n");
        p.Feed.Pop();
    }

    public override void _Input(InputEvent input)
    {
        if (Visible && SuggestInput(input)) { GetViewport().SetInputAsHandled(); return; }
        if (!Visible || input is not InputEventKey {Pressed:true} key || !_active.Input.HasFocus()) return;
        var edit=_active.Input;
        if (key.Keycode==Key.Escape) { edit.Clear(); edit.ReleaseFocus(); }
        else if (key.Keycode is Key.Up or Key.Down)
        {
            if (_active.History==_history.Count) _active.Draft=edit.Text;
            _active.History=Math.Clamp(_active.History+(key.Keycode==Key.Up?-1:1),0,_history.Count);
            edit.Text=_active.History==_history.Count ? _active.Draft : _history[_active.History];
            edit.CaretColumn=edit.Text.Length;
            Suggest(edit.Text);
        }
        else return;
        GetViewport().SetInputAsHandled();
    }

    /// <summary>Puts a piece of text where the player is writing.</summary>
    internal void Insert(string piece)
    {
        var edit=_active.Input;
        if (!edit.HasFocus()) edit.GrabFocus();
        bool apart=edit.CaretColumn>0 && !char.IsWhiteSpace(edit.Text[edit.CaretColumn-1]);
        edit.InsertTextAtCaret((apart ? " " : "")+piece+" ");
        _suggest.Hide();
    }
    internal string DraftForTest { get=>_active.Input.Text; set=>_active.Input.Text=value; }

    internal void Begin(string prefix)
    {
        Activate(_active);
        _active.Input.GrabFocus();
        _active.Input.Text=prefix;
        _active.Input.CaretColumn=prefix.Length;
        Suggest(prefix);
    }
}
