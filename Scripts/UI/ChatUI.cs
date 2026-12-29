using Godot;
using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Items;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal enum ChatKind { Say, Emote, Shout, Ooc, Auction, Group, Guild, Tell, Combat, Loot, Quest, System, Reports, Raid, General, Yell, Channel, Faction }

internal partial class ChatUI : CanvasLayer
{
    private static readonly ChatKind[] Kinds = Enum.GetValues<ChatKind>();
    private sealed class Layout
    {
        public string Title { get; set; } = "General";
        public int X { get; set; } = 15;
        public int Y { get; set; }
        public int W { get; set; } = 440;
        public int H { get; set; } = 220;
        public int Mask { get; set; } = (1 << Kinds.Length)-1;
        /// <summary>What a window with ready filters has taken over from another. It goes back when the window closes.</summary>
        public int Took { get; set; }
        public ChatKind Send { get; set; }
        /// <summary>The channel, when messages go to one that a player has named.</summary>
        public string Room { get; set; } = "";
        /// <summary>How many kinds of chat there were when this was written. Newer ones join in where shouts are shown.</summary>
        public int Known { get; set; }
        public bool Locked { get; set; }
        public bool Times { get; set; } = true;
        /// <summary>The kind in brackets before each line. Its color tells it as well.</summary>
        public bool Labels { get; set; } = true;
        public Amount Amount { get; set; }
        /// <summary>Windows with the same number lie in one place as tabs. 0 is a window by itself.</summary>
        public int Stack { get; set; }
        /// <summary>A number of its own, for the windows that are snapped to it.</summary>
        public int Id { get; set; }
        /// <summary>Another tab lies in front.</summary>
        public bool Back { get; set; }
        /// <summary>For each shape of screen. X, Y, W and H are from before there were several.</summary>
        public List<ScreenPlace>? Places { get; set; }
    }
    /// <summary>Lines that the player does not want to see in any window: what they have in common, and one of them to show.</summary>
    private sealed record Hidden(ChatKind Kind,string Sort,string Text);
    private sealed class Saved
    {
        public List<Layout> Windows { get; set; } = [];
        public List<Hidden> Hidden { get; set; } = [];
        public Dictionary<string,string> Colors { get; set; } = [];
    }
    /// <summary>A new window that already shows the right lines.</summary>
    private sealed record Ready(string Title,ChatKind Send,params ChatKind[] Shows)
    {
        public int Mask => Shows.Aggregate(0,(mask,kind)=>mask | 1<<(int)kind);
    }
    private static readonly Ready[] ReadyWindows=[
        new("Combat",ChatKind.Say,ChatKind.Combat),
        new("Talk",ChatKind.Say,ChatKind.Say,ChatKind.Emote,ChatKind.Shout,ChatKind.Ooc,ChatKind.Auction,ChatKind.General,ChatKind.Yell,ChatKind.Tell,ChatKind.Guild,ChatKind.Channel),
        new("Group and raid",ChatKind.Group,ChatKind.Group,ChatKind.Raid),
        new("Loot and quests",ChatKind.Say,ChatKind.Loot,ChatKind.Quest),
        new("System",ChatKind.Say,ChatKind.System,ChatKind.Reports,ChatKind.Faction),
        new("Empty",ChatKind.Say)];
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
        public WindowGesture Drag = null!;
        /// <summary>The titles of all windows that lie here, if there are several.</summary>
        public Control Tabs = null!;
        /// <summary>The kind of the last line that came while another tab was in front.</summary>
        public ChatKind? News;
        /// <summary>The lines as they stand here, one for each paragraph, and how often each came.</summary>
        public readonly List<(Line Line,int Times)> Shown = new();
        public bool Accepts(ChatKind kind) => (Data.Mask & (1 << (int)kind)) != 0;
    }
    internal sealed record Line(long Seq, DateTimeOffset Time, ChatKind Kind, string Text)
    {
        public string? Sort;
        /// <summary>As it was written last.</summary>
        public Color Drawn;
    }
    private readonly List<Pane> _panes = new();
    private List<Hidden> _hidden = [];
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
    /// <summary>Everybody who is around, for lines that differ only in a name.</summary>
    internal Func<IEnumerable<string>>? Names;
    /// <summary>The description of an item that somebody has linked.</summary>
    internal Func<string,Card[]>? CardsOf;
    internal int WindowCount => _panes.Count;
    internal IReadOnlyList<Panel> PanelsForTest => _panes.Select(p=>p.Panel).ToArray();

    public override void _Ready()
    {
        Layer = 12;
        _root = Root(this,"Chat");
        _suggest = new(_root);
        AddChild(_menu);
        Dropdown.Dress(_menu,15);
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
            string text = File.ReadAllText(path);
            // Before there were hidden lines, only the windows were written.
            var saved = text.TrimStart().StartsWith('[') ? new() { Windows=JsonSerializer.Deserialize<List<Layout>>(text) ?? [] } : JsonSerializer.Deserialize<Saved>(text);
            var layouts = saved?.Windows;
            if (layouts == null || layouts.Count == 0 || layouts.Any(d => d == null || d.Send < ChatKind.Say || !MaySend(d.Send))) return;
            foreach (var p in _panes) { p.Panel.Hide(); p.Panel.QueueFree(); }
            _panes.Clear();
            _hidden=(saved!.Hidden ?? []).Where(h=>h is { Sort: not null, Text: not null })
                .Select(h=>h.Kind==ChatKind.System && h.Text.StartsWith("Your faction standing with ") ? h with { Kind=ChatKind.Faction } : h).ToList();
            _colors=Valid(saved.Colors);
            foreach (var stack in layouts.GroupBy(d=>d.Stack))
            {
                var front=stack.FirstOrDefault(d=>!d.Back) ?? stack.First();
                foreach (var d in stack) d.Back=d.Stack!=0 && d!=front;
                if (stack.Count()==1) front.Stack=0;
            }
            foreach (var d in layouts) { 
                if(d.Mask==(1<<(int)ChatKind.Raid)-1) d.Mask|=1<<(int)ChatKind.Raid;
                if((d.Mask & 1<<(int)ChatKind.Shout)!=0) foreach(var kind in Kinds.Where(k=>k is > ChatKind.Raid and not ChatKind.Faction && (int)k>=d.Known)) d.Mask|=1<<(int)kind;
                // Standings were System lines before they had a kind of their own.
                if((int)ChatKind.Faction>=d.Known && (d.Mask & 1<<(int)ChatKind.System)!=0) d.Mask|=1<<(int)ChatKind.Faction;
                Create(d);
            }
            // Whoever has a window for talking types there.
            _active = _panes.Find(p=>!p.Data.Back && p.Accepts(p.Data.Send)) ?? _panes[0];
            foreach (var p in _panes) Strip(p);
        }
        catch (Exception ex) { GD.PushWarning("Chat layout load failed: "+ex.Message); }
    }

    /// <summary>The windows of another character. Without a file it is the one that everybody starts with.</summary>
    internal void Reread(string path)
    {
        if (File.Exists(path)) { LoadLayout(path); return; }
        foreach (var p in _panes) { p.Panel.Hide(); p.Panel.QueueFree(); }
        _panes.Clear();
        _hidden=[];
        _colors=[];
        _file=null;
        NewWindow();
        _file=path;
    }

    private void Save()
    {
        if (_file == null) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
            foreach (var p in _panes) p.Data.Known=Kinds.Length;
            File.WriteAllText(_file,JsonSerializer.Serialize(new Saved { Windows=_panes.Select(p=>p.Data).ToList(), Hidden=_hidden, Colors=_colors }));
        }
        catch (Exception ex) { GD.PushWarning("Chat layout save failed: "+ex.Message); }
    }

    /// <summary>One of the ready windows by its name, or a window that shows everything.</summary>
    internal void NewWindow(string title = "")
    {
        if (_panes.Count>0 && Array.Find(ReadyWindows,r=>r.Title.Equals(title,StringComparison.OrdinalIgnoreCase)) is { } ready) { Open(ready,_active); return; }
        int i = _panes.Count;
        Create(new Layout { Title=title.Length>0 ? title : i==0 ? "General" : "Chat "+(i+1),
            Places=[Placed(new(15+25*i,_root.Size.Y-240-i*55),new(440,220),_root.Size)] });
        Save();
    }

    /// <summary>A window with ready filters. Its lines leave the window it was made from, unless that one shows nothing else.</summary>
    private void Open(Ready ready,Pane from)
    {
        int took=from.Data.Mask & ready.Mask;
        if (took==from.Data.Mask) took=0;
        from.Data.Mask&=~took;
        Create(new Layout { Title=ready.Title, Mask=ready.Mask, Took=took, Send=ready.Send, Amount=from.Data.Amount, Times=from.Data.Times, Labels=from.Data.Labels, Places=[Placed(FreeSpot(from),from.Panel.Size,_root.Size)] });
        // The key for chatting stays with the window in which the player sees what they say.
        if (!_active.Accepts(_active.Data.Send)) _active=from;
        if (took!=0) Replay(from);
        Save();
    }

    /// <summary>Above the window or beside it, where nothing else of the HUD is.</summary>
    private Vector2 FreeSpot(Pane by)
    {
        const float gap=5;
        var (at,size)=(by.Panel.Position,by.Panel.Size);
        for (int far=1;far<=6;far++)
            foreach (var way in Enumerable.Range(-far,2*far+1).SelectMany(x=>new Vector2[] { new(x,Math.Abs(x)-far),new(x,far-Math.Abs(x)) }).OrderBy(w=>Math.Abs(w.X)).ThenBy(w=>w.Y).ThenByDescending(w=>w.X))
            {
                var spot=new Rect2(at+way*(size+new Vector2(gap,gap)),size);
                if (new Rect2(Vector2.Zero,_root.Size).Encloses(spot) && ScreenPlaces.IsFree(spot)) return spot.Position;
            }
        return at+new Vector2(25,-55);
    }

    private void Close(Pane p)
    {
        Leave(p);
        WindowSnap.Forget(p.Panel);
        _panes.Remove(p); p.Panel.Hide(); p.Panel.QueueFree();
        // What the player has hidden here stays hidden, and what another window shows need not come back.
        int back=_panes.Aggregate(p.Data.Took & p.Data.Mask,(mask,other)=>mask & ~other.Data.Mask);
        if (back!=0) { _panes[0].Data.Mask|=back; Replay(_panes[0]); }
        if (_active==p) _active=_panes.Find(o=>o.Accepts(o.Data.Send)) ?? _panes[0];
        Save();
    }

    private List<Pane> Stack(Pane p)=>p.Data.Stack==0 ? [p] : _panes.FindAll(o=>o.Data.Stack==p.Data.Stack);

    /// <summary>Brings one tab of a stack to the front.</summary>
    private void Front(Pane p)
    {
        var stack=Stack(p);
        var old=stack.Find(o=>!o.Data.Back) ?? p;
        foreach (var o in stack) { o.Data.Back=o!=p; o.Panel.Visible=o==p; }
        p.News=null;
        if (old!=p) { Follow(p,old); WindowSnap.Replace(old.Panel,p.Panel); }
        foreach (var o in stack) Strip(o);
    }

    /// <summary>A window takes the place and size of another, on every screen.</summary>
    private static void Follow(Pane p,Pane other)
    {
        var places=other.Data.Places!.Select(o=>o.Copy()).ToList();
        p.Data.Places!.Clear();
        p.Data.Places.AddRange(places);
        p.Data.Locked=other.Data.Locked;
        Fit(p);
    }

    /// <summary>The window becomes a tab of the one it was dropped on, with all of its own tabs.</summary>
    private void Join(Pane p,Pane other)
    {
        if (other.Data.Stack==0) other.Data.Stack=_panes.Max(o=>o.Data.Stack)+1;
        foreach (var o in Stack(p)) { o.Data.Stack=other.Data.Stack; o.Data.Back=true; Follow(o,other); }
        Front(p);
        Save();
    }

    /// <summary>The window is no tab any more.</summary>
    private void Leave(Pane p)
    {
        if (p.Data.Stack==0) return;
        var rest=Stack(p);
        rest.Remove(p);
        bool front=!p.Data.Back;
        (p.Data.Stack,p.Data.Back)=(0,false);
        if (rest.Count==1) rest[0].Data.Stack=0;
        if (front) { Follow(rest[0],p); WindowSnap.Replace(p.Panel,rest[0].Panel); }
        Front(front ? rest[0] : rest.Find(o=>!o.Data.Back)!);
        p.Panel.Show();
        Strip(p);
    }

    /// <summary>The titles at the top of a window.</summary>
    private void Strip(Pane p)
    {
        var stack=Stack(p);
        Clear(p.Tabs);
        p.Heading.Visible=stack.Count==1;
        if (p.Data.Back || stack.Count==1) return;
        int wide=Math.Min(130,((int)p.Panel.Size.X-120)/stack.Count);
        for (int i=0;i<stack.Count;i++)
        {
            var tab=stack[i];
            var b=Btn(p.Tabs,tab.Data.Title,i*wide,0,wide-3,24,()=>{ Front(tab); _active=tab; Save(); },tab==p,13);
            b.TooltipText=tab.Data.Title;
            if (tab.News is { } kind)
            {
                At(b,new ColorRect { Color=ColorOf(kind), MouseFilter=Control.MouseFilterEnum.Ignore },6,20,wide-15,2);
                b.AddThemeColorOverride("font_color",ColorOf(kind));
            }
            Vector2 press=default;
            b.GuiInput+=e=>
            {
                if (e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Left} click) press=click.GlobalPosition;
                if (e is not InputEventMouseMotion motion || !motion.ButtonMask.HasFlag(MouseButtonMask.Left) || motion.GlobalPosition.DistanceTo(press)<25 || tab.Data.Locked) return;
                b.AcceptEvent();
                // The button goes with its row, so it has to be done with this event first.
                var at=motion.GlobalPosition;
                Callable.From(()=>{ if (tab.Data.Stack!=0) { Pull(tab,at); tab.Drag.Take(at); } }).CallDeferred();
            };
        }
    }

    /// <summary>Takes a tab out as a window of its own, under the pointer.</summary>
    private void Pull(Pane p,Vector2 pointer)
    {
        Leave(p);
        _active=p;
        p.Panel.MoveToFront();
        p.Place(pointer-_root.GlobalPosition-new Vector2(60,16),p.Panel.Size);
        Settle(p);
        Save();
    }

    /// <summary>Notes where a window is now, for its tabs too.</summary>
    private void Settle(Pane p)
    {
        var place=p.Places.Edit();
        (place.Width,place.Height)=(p.Panel.Size.X,p.Panel.Size.Y);
        p.Places.MoveTo(p.Panel.Position,p.Panel.Size);
        foreach (var o in Stack(p)) if (o!=p) Follow(o,p);
    }

    /// <summary>The window that this one would join if it were dropped now.</summary>
    private Pane? Under(Pane p)
    {
        // Several windows together do not become a tab, nor does one that is about to snap to an edge.
        return WindowSnap.WouldSnap || WindowSnap.Grouped(p.Panel) ? null : Over(p);
    }

    private Pane? Over(Pane p)
    {
        var mouse=p.Drag.Pointer;
        return _panes.FindLast(o=>!o.Data.Back && !Stack(p).Contains(o) && o.Panel.GetGlobalRect().HasPoint(mouse));
    }

    private void Light(Pane? over)
    {
        foreach (var p in _panes) p.Panel.AddThemeStyleboxOverride("panel",Style(p==over ? "221d13f2" : "0c0e16e8",p==over ? Gold : "77603a",12));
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
        if (d.Id<=0 || _panes.Exists(o=>o.Data.Id==d.Id)) d.Id=Enumerable.Range(1,_panes.Count+1).First(id=>!_panes.Exists(o=>o.Data.Id==id));
        var p = new Pane(d);
        _panes.Add(p);
        _active = p;
        var panel = p.Panel = Box(_root,0,0,440,220,"0c0e16e8","77603a",12);
        panel.MouseFilter = Control.MouseFilterEnum.Stop;
        panel.ClipContents = true;
        p.Heading = Txt(panel,d.Title,14,2,220,29,16,Gold,true);
        p.Heading.ClipText = true;
        p.Tabs = At(panel,new Control { MouseFilter=Control.MouseFilterEnum.Ignore },10,4,0,0);
        panel.Visible = !d.Back;
        var add = Btn(panel,"+",0,4,28,24,()=>ReadyMenu(p),size:17);
        add.Name="New";
        add.TooltipText = "New chat window";
        var options = Btn(panel,"Filters",0,4,66,24,()=>Menu(p,false),size:13);
        options.TooltipText = "Channels and window settings";
        options.Name="Filters";
        p.Feed = At(panel,Skin.Feed(new RichTextLabel { ScrollFollowing=true, SelectionEnabled=true,
            BbcodeEnabled=false, ContextMenuEnabled=false, MouseFilter=Control.MouseFilterEnum.Pass }),10,33,420,140);
        p.Feed.AddThemeConstantOverride("line_separation",2);
        p.Feed.MetaUnderlined=false;
        ItemSight? link=null;
        p.Feed.MetaHoverStarted += meta => { if (CardsOf?.Invoke(meta.AsString()) is { } cards) { link=cards.FirstOrDefault()?.Sight; HoverCard.Show(p.Feed,cards); } };
        p.Feed.MetaHoverEnded += _ => { link=null; HoverCard.Hide(p.Feed); };
        p.Feed.GuiInput += e =>
        {
            if (e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} click) return;
            if (link==null)
            {
                if (LineAt(p,click.Position) is not { } line) return;
                p.Feed.AcceptEvent();
                LineMenu(p,line);
                return;
            }
            p.Feed.AcceptEvent();
            HoverCard.Hide(p.Feed);
            HoverCard.Opened?.Invoke(link);
        };
        p.Channel = Btn(panel,d.Send==ChatKind.Channel ? d.Room : d.Send.ToString(),10,0,68,29,()=>Menu(p,true),true,13);
        p.Input = At(panel,new LineEdit { MaxLength=500, PlaceholderText=$"{KeyBindings.Name(GameAction.Chat)} to chat  ·  /help" },84,0,300,29);
        Field(p.Input);
        Letter(p);
        p.Input.FocusEntered += () => { Activate(p); p.History=_talk.History.Count; };
        p.Input.TextChanged += Suggest;
        p.Input.FocusExited += () => _suggest.Hide();
        p.Input.TextSubmitted += text =>
        {
            p.Input.Clear();
            p.Input.ReleaseFocus();
            text = text.Trim();
            if (text.Length==0) return;
            if (_talk.History.Count==0 || _talk.History[^1]!=text) _talk.History.Add(text);
            if (_talk.History.Count>100) _talk.History.RemoveAt(0);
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
            panel.Size=live ? size : p.Places.Current.Exact ? size.Min(_root.Size) : WindowGesture.GridSize(_root,size.Max(new Vector2(285,140)));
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
            WindowSnap.Touch(panel);
        }
        bool moved=false;
        var drag = p.Drag = new WindowGesture { Locked=()=>d.Locked, Changed=(pos,_)=>{ moved=true; Place(pos,panel.Size); Light(Under(p)); },
            Reflow=(corner,dir,start,delta)=>{
                var room=new Vector2(dir.X<0 ? corner.X : _root.Size.X-corner.X,dir.Y<0 ? corner.Y : _root.Size.Y-corner.Y);
                var size=(start+delta).Max(new Vector2(285,140)).Min(room);
                p.Places.Edit().Exact=false;
                Place(corner-size*(-dir).Max(Vector2.Zero),size,true);
            },
            Finished=()=>{
                Place(panel.Position,panel.Size);
                Settle(p);
                Light(null);
                if (moved && Under(p) is { } other) Join(p,other);
                else Strip(p);
                moved=false;
                Save();
            }};
        drag.Bind(panel);
        p.Place = (point,size)=>Place(point,size);
        Vector2? Fitted(bool wide,float length)
        {
            var size=wide ? new Vector2(length,panel.Size.Y) : new(panel.Size.X,length);
            return size.X>=285 && size.Y>=140 && size.X<=_root.Size.X && size.Y<=_root.Size.Y ? size : null;
        }
        WindowSnap.Add(new() { Key="chat"+d.Id,Root=_root,Panel=panel,Places=p.Places,Hud=true,Locked=()=>d.Locked,Fitted=Fitted,
            Fit=(wide,length)=>
            {
                if (Fitted(wide,length) is not { } size) return;
                p.Places.Edit().Exact=true;
                Place(panel.Position,size);
                Settle(p);
                Strip(p);
            },
            Save=()=>{ Settle(p); Save(); },
            Into=()=>Over(p) is { } other ? (other.Panel,drag.Pointer) : null });
        Fit(p);
        Replay(p);
    }

    private static void Fit(Pane p) => p.Place(null,new(p.Places.Current.Width,p.Places.Current.Height));

    private void Activate(Pane p)
    {
        _active=p;
        if (p.Data.Back) Front(p);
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
            foreach (var (amount,id) in Amounts)
            {
                _menu.AddRadioCheckItem(amount.ToString(),id);
                _menu.SetItemChecked(_menu.ItemCount-1,d.Amount==amount);
            }
            _menu.AddSeparator();
            if (_hidden.Count>0) _menu.AddItem("Hidden lines",104);
            Check("Show timestamps",100,d.Times);
            Check("Show labels",105,d.Labels);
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
            else if (id==102) { Callable.From(()=>ReadyMenu(p)).CallDeferred(); return; }
            else if (id==103 && _panes.Count>1)
            { Close(p); return; }
            else if (id==104) { Callable.From(HiddenMenu).CallDeferred(); return; }
            else if (Array.FindIndex(Amounts,a=>a.Id==id) is >=0 and var which)
            {
                d.Amount=Amounts[which].Amount;
                foreach (var (_,other) in Amounts) _menu.SetItemChecked(_menu.GetItemIndex(other),other==id);
            }
            else
            {
                if (id==100) d.Times=!d.Times;
                else if (id==105) d.Labels=!d.Labels;
                else if (id==101) d.Locked=!d.Locked;
                else d.Mask ^= 1<<id;
                int index=_menu.GetItemIndex(id);
                _menu.SetItemChecked(index,!_menu.IsItemChecked(index));
            }
            Replay(p); Save();
        };
        ShowMenu();
    }

    private static readonly (Amount Amount,int Id)[] Amounts=[(Amount.Everything,110),(Amount.Normal,111),(Amount.Quiet,112)];

    private Line? LineAt(Pane p,Vector2 at)
    {
        var feed=p.Feed;
        float y=at.Y-feed.GetThemeStylebox("normal").GetMargin(Side.Top)+(float)feed.GetVScrollBar().Value;
        if (y<0 || y>=feed.GetContentHeight()) return null;
        for (int i=p.Shown.Count-1;i>=0;i--) if (feed.GetParagraphOffset(i)<=y) return p.Shown[i].Line;
        return null;
    }

    private string SortOf(Line line)=>line.Sort??=ChatLines.Sort(ItemLinks.Plain(line.Text),Names?.Invoke() ?? []);

    /// <summary>What can be done with a line: away with it, or into another window.</summary>
    private void LineMenu(Pane p,Line line)
    {
        Activate(p);
        var kind=line.Kind;
        int bit=1<<(int)kind;
        var ready=Array.Find(ReadyWindows,r=>r.Title==kind.ToString()) ?? new(kind.ToString(),MaySend(kind) && kind!=ChatKind.Channel ? kind : ChatKind.Say,kind);
        var items=new List<(string Text,Action Do)>();
        if (!ChatLines.Spoken(kind)) items.Add(("Hide lines like this",()=>Hide(line)));
        if (p.Data.Mask!=bit)
        {
            items.Add(($"Hide {kind} here",()=>{ p.Data.Mask&=~bit; Replay(p); Save(); }));
            items.Add(($"Move {kind} to its own window",()=>Open(ready,p)));
        }
        foreach (var other in _panes.Where(o=>o!=p && !o.Accepts(kind)).Take(6))
            items.Add(($"Move {kind} to \"{other.Data.Title}\"",()=>
            {
                if (p.Data.Mask!=bit) p.Data.Mask&=~bit;
                other.Data.Mask|=bit;
                other.Data.Took|=bit;
                Replay(p); Replay(other); Save();
            }));
        if (_hidden.Count>0) items.Add(("Hidden lines",()=>Callable.From(HiddenMenu).CallDeferred()));
        items.Add(("Filters",()=>Callable.From(()=>Menu(p,false)).CallDeferred()));
        _menu.Clear();
        for (int i=0;i<items.Count;i++) _menu.AddItem(items[i].Text,i);
        _choose=id=>items[id].Do();
        ShowMenu();
    }

    private void Hide(Line line)
    {
        string sort=SortOf(line);
        if (!_hidden.Exists(h=>h.Kind==line.Kind && h.Sort==sort)) _hidden.Add(new(line.Kind,sort,ItemLinks.Plain(line.Text)));
        Refresh();
    }

    /// <summary>One line of each hidden sort. A click brings that sort back.</summary>
    private void HiddenMenu()
    {
        _menu.Clear();
        for (int i=0;i<_hidden.Count;i++)
        {
            string text=_hidden[i].Text;
            _menu.AddCheckItem(text.Length>70 ? text[..70]+"…" : text,i);
            _menu.SetItemChecked(i,true);
        }
        var all=_hidden.ToArray();
        _choose=id=>
        {
            if (!_hidden.Remove(all[id])) _hidden.Add(all[id]);
            _menu.SetItemChecked(id,_hidden.Contains(all[id]));
            Refresh();
        };
        ShowMenu();
    }

    private void Refresh()
    {
        foreach (var p in _panes) Replay(p);
        Save();
    }

    private void ReadyMenu(Pane p)
    {
        _menu.Clear();
        for (int i=0;i<ReadyWindows.Length;i++) _menu.AddItem(ReadyWindows[i].Title,i);
        _choose=id=>Open(ReadyWindows[id],p);
        ShowMenu();
    }

    private void ShowMenu()
    {
        _menu.ResetSize();
        _menu.Popup(new Rect2I((Vector2I)_root.GetGlobalMousePosition(),Vector2I.Zero));
    }

    internal void Rename(string name)
    {
        _active.Heading.Text=_active.Data.Title=name;
        Strip(_active);
        Save();
    }
    internal void ClearView() { _active.Cleared=_talk.Seq; Replay(_active); }

    internal IEnumerable<string> Texts => _talk.Lines.Select(l => l.Text);

    internal void Write(ChatKind kind,string text,DateTimeOffset time)
    {
        var line=new Line(++_talk.Seq,time,kind,text);
        _talk.Lines.Enqueue(line);
        if (_talk.Lines.Count>550) { while (_talk.Lines.Count>500) _talk.Lines.Dequeue(); foreach (var p in _panes) Replay(p); return; }
        foreach (var p in _panes)
        {
            if (!Render(p,line) || !p.Data.Back || p.News==kind) continue;
            p.News=kind;
            Strip(Stack(p).Find(o=>!o.Data.Back)!);
        }
    }
    private void Replay(Pane p)
    {
        p.Feed.Clear();
        p.Shown.Clear();
        foreach (var line in _talk.Lines) Render(p,line);
    }
    /// <returns>Whether the window shows the line.</returns>
    private bool Render(Pane p,Line line)
    {
        if (!p.Accepts(line.Kind) || line.Seq<=p.Cleared || !ChatLines.Fits(p.Data.Amount,line.Kind,line.Text)) return false;
        if (_hidden.Exists(h=>h.Kind==line.Kind) && SortOf(line) is var sort && _hidden.Exists(h=>h.Kind==line.Kind && h.Sort==sort)) return false;
        // The same thing again counts on. What somebody says, or how hard a blow was, stays in its order.
        int times=1,back=ChatLines.Spoken(line.Kind) || ChatLines.Counts(line.Text) ? 1 : 8;
        for (int i=p.Shown.Count-1;i>=0 && i>=p.Shown.Count-back;i--)
        {
            var (old,count)=p.Shown[i];
            if (old.Kind!=line.Kind || old.Text!=line.Text || line.Time-old.Time>TimeSpan.FromSeconds(30)) continue;
            times=count+1;
            p.Feed.RemoveParagraph(i);
            p.Shown.RemoveAt(i);
            break;
        }
        p.Shown.Add((line,times));
        if (p.Data.Times)
        {
            p.Feed.PushColor(new Color(Muted));
            p.Feed.AddText(line.Time.ToString("HH:mm")+"  ");
            p.Feed.Pop();
        }
        p.Feed.PushColor(line.Drawn=ColorOf(line.Kind));
        if (p.Data.Labels) p.Feed.AddText($"[{line.Kind}] ");
        foreach (var (text,id) in ItemLinks.Pieces(line.Text))
        {
            if (id==null) { p.Feed.AddText(Coins.In(text)); continue; }
            p.Feed.PushMeta(id);
            p.Feed.PushColor(ColorOf(Links));
            p.Feed.AddText(text);
            p.Feed.Pop();
            p.Feed.Pop();
        }
        p.Feed.Pop();
        if (times>1)
        {
            p.Feed.PushColor(new Color(Muted));
            p.Feed.AddText($"  (×{times})");
            p.Feed.Pop();
        }
        p.Feed.AddText("\n");
        return true;
    }

    public override void _Input(InputEvent input)
    {
        if (Visible && SuggestInput(input)) { GetViewport().SetInputAsHandled(); return; }
        if (!Visible || input is not InputEventKey {Pressed:true} key || !_active.Input.HasFocus()) return;
        var edit=_active.Input;
        if (key.Keycode==Key.Escape) { edit.Clear(); edit.ReleaseFocus(); }
        else if (key.Keycode is Key.Up or Key.Down)
        {
            if (_active.History==_talk.History.Count) _active.Draft=edit.Text;
            _active.History=Math.Clamp(_active.History+(key.Keycode==Key.Up?-1:1),0,_talk.History.Count);
            edit.Text=_active.History==_talk.History.Count ? _active.Draft : _talk.History[_active.History];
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
    internal PopupMenu MenuForTest => _menu;
    internal void OpenFiltersForTest() => Menu(_active,false);
    /// <summary>What a chat window shows now.</summary>
    internal string FeedForTest(int window) => _panes[window].Feed.GetParsedText();
    /// <summary>The middle of the line that has this text, on screen.</summary>
    internal Vector2? SpotForTest(int window,string text)
    {
        var p=_panes[window];
        int at=p.Shown.FindIndex(s=>s.Line.Text.Contains(text));
        if (at<0) return null;
        return p.Feed.GetGlobalTransform()*new Vector2(60,p.Feed.GetParagraphOffset(at)-(float)p.Feed.GetVScrollBar().Value+p.Feed.GetThemeStylebox("normal").GetMargin(Side.Top)+8);
    }
    internal Color LineColorForTest(int window,string text)=>_panes[window].Shown.Find(s=>s.Line.Text.Contains(text)).Line.Drawn;
    /// <summary>The line at the upper edge of a window that is scrolled up.</summary>
    internal string UpperForTest(int window)=>Upper(_panes[window]).Top is { } top ? _panes[window].Shown.Find(s=>s.Line.Seq==top).Line.Text : "";
    internal void ScrollForTest(int window,string text)=>_panes[window].Feed.GetVScrollBar().Value=_panes[window].Feed.GetParagraphOffset(_panes[window].Shown.FindIndex(s=>s.Line.Text.Contains(text)))+4;
    internal string TypedForTest(int window,string? text=null)=>text==null ? _panes[window].Input.Text : _panes[window].Input.Text=text;
    internal void DropForTest(int window,int other)=>Join(_panes[window],_panes[other]);
    internal string TabsForTest(int window)=>string.Join("|",_panes[window].Tabs.GetChildren().OfType<Button>().Select(b=>b.Text+(b.GetChildCount()>0 ? "*" : "")));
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
