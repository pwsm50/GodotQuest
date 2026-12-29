using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

public partial class ActionBarUI : CanvasLayer
{
    public const int SlotsPerPage=12;
    private const int Cell=65, Wing=25;
    private readonly CharacterState _character;
    private readonly CombatEngine _engine;
    private readonly Control _root;
    private readonly List<Bar> _bars=new();
    private readonly List<AbilityDef> _known=new();
    private Bar? _active;
    private Bar? _source;
    private int _sourceIndex;
    private bool _releasedOutside;
    private readonly Control _dismiss,_top;
    private readonly Panel _menu;
    private int _level,_learned;
    internal MacroBook Macros { get; set; } = null!;
    internal void RefreshMacros()
    {
        foreach(var b in _bars)
        {
            for(int i=0;i<SlotsPerPage;i++)
                if(b.Data.Slots[i]?.StartsWith("macro:")==true && Macros.Find(b.Data.Slots[i])==null)
                    b.Data.Slots[i]="";
            Render(b);
        }
    }
    private sealed class Bar
    {
        public required HotbarSave Data;
        public required Panel Frame;
        public required Panel Extension;
        public WindowGesture Gesture=null!;
        public ScreenPlaces Places=null!;
        public Vector2 ResizeAnchor, ResizeDirection;
        public Button[] Buttons=new Button[SlotsPerPage];
        public TextureRect?[] Images=new TextureRect?[SlotsPerPage];
        public StackBadge?[] Counts=new StackBadge?[SlotsPerPage];
        public CooldownShade?[] Waits=new CooldownShade?[SlotsPerPage];
        public KeyLabel[] Keys=new KeyLabel[SlotsPerPage];
    }
    public int TotalKnownCount=>_known.Count;
    public int PageCount=>_bars.Count;
    public int SlotCount=>_bars.Sum(b=>b.Data.Slots.Count(id=>!string.IsNullOrEmpty(id)));
    public bool HotkeysEnabled {get;set;}=true;
    internal Rect2? TooltipBounds=>HoverCard.BoundsForTest(this);
    internal bool ShowingExtension(int bar)=>_bars[bar].Extension.Visible;
    internal Control MenuForTest=>_menu;
    private const string SlotGroup="ActionSlots";
    internal static bool IsSlot(Control control)=>control.IsInGroup(SlotGroup);
    internal CooldownShade? WaitForTest(int index,int bar=0)=>_bars[bar].Waits[index];
    internal Button SlotButtonForTest(int index,int bar=0)=>_bars[bar].Buttons[index];
    public ActionBarUI(CharacterState character,CombatEngine engine)
    {
        Name="ActionBarUI";
        Layer=15;
        _character=character;
        _engine=engine;
        _root=new Control {Name="ActionBarRoot",MouseFilter=Control.MouseFilterEnum.Ignore};
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.Resized+=()=>{foreach(var b in _bars) Layout(b);};
        var popup=new CanvasLayer {Layer=27};
        AddChild(popup);
        _dismiss=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};
        _top=new Control {MouseFilter=Control.MouseFilterEnum.Ignore};
        popup.AddChild(_top);
        _top.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        popup.AddChild(_dismiss);
        _dismiss.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _dismiss.GuiInput+=e=>{if(e is InputEventMouseButton {Pressed:true})CloseMenu();};
        _menu=Box(_dismiss,0,0,316,244,"101219","77603a");
        _menu.MouseFilter=Control.MouseFilterEnum.Stop;
        VisibilityChanged+=()=>{ if(!Visible) { CloseMenu(); HideTip(); } };
        Refresh();
        _character.Changed+=OnChanged;
    }
    private void OnChanged()
    {
        if(_level!=_character.Level || _learned!=_character.KnownAbilityIds.Count)Refresh();
    }
    public override void _EnterTree() { KeyBindings.Changed+=MarkMain; MarkMain(); }
    public override void _ExitTree() { KeyBindings.Changed-=MarkMain; _character.Changed-=OnChanged; }

    /// <summary>The keys work on one hotbar, the main one. Only that one shows them, and among several its frame is golden.</summary>
    private void MarkMain()
    {
        foreach(var b in _bars)
        {
            b.Frame.AddThemeStyleboxOverride("panel",Style("0e1018f4",b==_active && _bars.Count>1 ? Gold : "735d37",12));
            for(int i=0;i<SlotsPerPage;i++)b.Keys[i].Write(b==_active ? KeyBindings.Short(GameAction.Slot1+i) : "");
        }
    }
    internal int MainForTest=>_bars.FindIndex(b=>b==_active);
    internal KeyLabel KeyForTest(int index,int bar=0)=>_bars[bar].Keys[index];

    public void Refresh()
    {
        _level=_character.Level;
        _learned=_character.KnownAbilityIds.Count;
        _known.Clear();
        _known.AddRange(AbilityDatabase.ForClass(_character.Class).Where(a=>Available(a.Id)).OrderBy(a=>a.Level).ThenBy(a=>a.Name));
        if(_bars.Count==0)
        {
            var initial=new HotbarSave();
            for(int i=0;i<Math.Min(SlotsPerPage,_known.Count);i++)initial.Slots[i]=_known[i].Id;
            AddBar(initial);
        }
        foreach(var b in _bars)Render(b);
    }

    /// <summary>Puts something newly learned on the first free slot of the first bar, if there is one.</summary>
    internal void Place(string id)
    {
        if(_bars.Count==0 || _bars.Any(b=>b.Data.Slots.Contains(id))) return;
        var slots=_bars[0].Data.Slots;
        int free=Array.FindIndex(slots,0,Math.Min(SlotsPerPage,slots.Length),string.IsNullOrEmpty);
        if(free>=0) slots[free]=id;
    }

    internal HotbarSave[] Snapshot()=>_bars.Select(b=>new HotbarSave{ Id=b.Data.Id,Places=b.Places.Copy(),X=b.Places.Current.X,Y=b.Places.Current.Y,Scale=b.Places.Current.Scale,Columns=b.Places.Current.Columns,Locked=b.Data.Locked,View=b.Data.View,Main=b==_active,Slots=b.Data.Slots.ToArray() }).ToArray();
    /// <summary>The bars go where these are and look like them. What lies on them stays, and so does the main one.</summary>
    internal void Arrange(HotbarSave[] like)
    {
        var mine=Snapshot();
        var bars=like.Select((b,i)=>new HotbarSave { Id=b.Id,X=b.X,Y=b.Y,Scale=b.Scale,Columns=b.Columns,View=b.View,Locked=b.Locked,
            Places=b.Places?.Select(p=>p.Copy()).ToList(),Main=i<mine.Length && mine[i].Main,Slots=i<mine.Length ? mine[i].Slots : new string[SlotsPerPage] }).ToList();
        // Nothing on a bar gets lost because the other character has fewer.
        bars.AddRange(mine.Skip(like.Length).Where(b=>b.Slots.Any(s=>!string.IsNullOrEmpty(s))));
        Restore(bars.ToArray(),[]);
    }
    internal void Restore(HotbarSave[]? saved,string[] legacy)
    {
        CloseMenu();
        foreach(var b in _bars)Folio.Discard(b.Frame);
        _bars.Clear(); _active=null;
        foreach(var data in saved??[])
        {
            if(data?.Slots==null)continue;
            var slots=new string[SlotsPerPage];
            Array.Copy(data.Slots,slots,Math.Min(slots.Length,data.Slots.Length));
            for(int i=0;i<slots.Length;i++)if(AbilityDatabase.IsRetired(slots[i]))slots[i]="";
            data.Slots=slots;
            AddBar(data);
        }
        if(_bars.Count==0 && legacy.Any(Available))
        {
            var first=new HotbarSave();
            Array.Copy(legacy,first.Slots,Math.Min(legacy.Length,SlotsPerPage));
            AddBar(first);
        }
        _active=_bars.Find(b=>b.Data.Main) ?? _bars.FirstOrDefault();
        Refresh();
        MarkMain();
    }

    private bool Available(string? id)=>!string.IsNullOrEmpty(id) && AbilityDatabase.Get(id) is {} a && _character.CanUse(a);
    private void SetView(Bar b,HotbarView view)
    {
        b.Data.View=view;
        b.Extension.Hide();
        Layout(b);
    }
    private static int Gap(Bar b) => b.Data.View switch { HotbarView.Compact=>0, HotbarView.Comfortable=>15, _=>5 };
    private const int SmallestIcon=30, LargestIcon=105;
    private static float IconSize(Bar b)
    {
        float size=Math.Clamp(Cell*b.Places.Current.Scale,SmallestIcon,LargestIcon);
        return b.Places.Current.Exact ? size : UiEditController.Snap(size);
    }
    /// <summary>As many icons side by side as keep them near their size, so that the bar is that wide or high.</summary>
    private (int Columns,float Icon,Vector2 Size)? Fitted(Bar b,bool wide,float length)
    {
        int gap=Gap(b);
        (int Columns,float Icon,Vector2 Size)? best=null;
        foreach(int columns in Enumerable.Range(1,SlotsPerPage).Where(c=>SlotsPerPage%c==0 || c==b.Places.Current.Columns))
        {
            int rows=(SlotsPerPage+columns-1)/columns;
            float icon=(length-gap)/(wide ? columns : rows)-gap;
            if(icon<SmallestIcon || icon>LargestIcon) continue;
            var size=new Vector2(columns,rows)*(icon+gap)+new Vector2(gap,gap);
            if(size.X>_root.Size.X+.1f || size.Y>_root.Size.Y+.1f) continue;
            if(best is not {} other || Math.Abs(Math.Log(icon/IconSize(b)))<Math.Abs(Math.Log(other.Icon/IconSize(b)))) best=(columns,icon,size);
        }
        return best;
    }
    private void Fit(Bar b,bool wide,float length)
    {
        if(Fitted(b,wide,length) is not {} fit) return;
        var place=b.Places.Edit();
        (place.Columns,place.Scale,place.Exact)=(fit.Columns,fit.Icon/Cell,true);
        var at=b.Frame.Position;
        Layout(b);
        PlaceBar(b,at);
    }
    private void Layout(Bar b,Vector2 preview=default)
    {
        if (_root.Size.X<1 || _root.Size.Y<1) return;
        int gap=Gap(b);
        float cell=IconSize(b), pitch=cell+gap;
        int maxCols=Math.Clamp((int)((_root.Size.X-gap)/pitch+.001f),1,SlotsPerPage);
        int maxRows=Math.Max(1,(int)((_root.Size.Y-gap)/pitch+.001f));
        int cols=Math.Clamp(b.Places.Current.Columns,Math.Min(maxCols,(SlotsPerPage+maxRows-1)/maxRows),maxCols);
        int rows=(SlotsPerPage+cols-1)/cols;
        var size=new Vector2(cols*pitch+gap,rows*pitch+gap).Max(preview);
        if(!b.Places.Current.Exact) size=WindowGesture.GridSize(_root,size);
        b.Frame.Size=size;
        b.Extension.Position=new Vector2(-Wing,0);
        b.Extension.Size=size+new Vector2(2*Wing,0);
        for(int i=0;i<SlotsPerPage;i++)
        {
            b.Buttons[i].Position=new Vector2(gap+i%cols*pitch,gap+(i/cols)*pitch);
            b.Buttons[i].Scale=Vector2.One*(cell/Cell);
        }
        b.Frame.Position=WindowGesture.GridPosition(_root,size,b.Places.Position(size));
        WindowSnap.Touch(b.Frame);
    }
    private void PlaceBar(Bar b,Vector2 pos)
    {
        b.Places.MoveTo(pos,b.Frame.Size);
        Layout(b);
    }
    private void CreateBar(Bar source)
    {
        var data=new HotbarSave { View=source.Data.View,Locked=source.Data.Locked };
        var size=source.Frame.Size*source.Frame.Scale;
        var origin=source.Frame.Position;
        var range=(_root.Size-size).Max(Vector2.Zero);
        var pos=origin;
        for(int k=1;k<=_bars.Count+1;k++)
        {
            bool found=false;
            foreach(int sign in new[]{-1,1})
            {
                var candidate=origin+new Vector2(0,sign*k*(size.Y+6));
                if(candidate.Y<0 || candidate.Y>range.Y || _bars.Any(other=>new Rect2(other.Frame.Position,other.Frame.Size*other.Frame.Scale).Intersects(new Rect2(candidate,size))))continue;
                pos=candidate;
                found=true;
                break;
            }
            if(found)break;
        }
        var place=source.Places.Current.Copy();
        (place.ScreenWide,place.ScreenHigh)=(_root.Size.X,_root.Size.Y);
        var fraction=pos/range.Max(Vector2.One);
        (place.X,place.Y)=(fraction.X,fraction.Y);
        data.Places=[place];
        AddBar(data);
    }
    internal void DeleteBar(int index)
    {
        if(_bars.Count<=1 || index<0 || index>=_bars.Count)return;
        var b=_bars[index];
        _bars.RemoveAt(index);
        WindowSnap.Forget(b.Frame);
        b.Frame.QueueFree();
        if(_active==b)_active=_bars[0];
        HideTip();
        foreach(var bar in _bars)Render(bar);
        MarkMain();
    }
    internal static int ReflowColumns(float available,int gap,float pitch,bool vertical,int slots=SlotsPerPage)
    {
        int count=Math.Clamp((int)MathF.Floor((available-gap)/pitch),1,slots);
        return vertical ? (slots+count-1)/count : count;
    }

    private void ResizeBar(Bar b,Vector2 anchor,Vector2 dir,Vector2 desired)
    {
        HideTip();
        int gap=Gap(b);
        float pitch=IconSize(b)+gap;
        var room=new Vector2(dir.X<0 ? anchor.X : _root.Size.X-anchor.X,dir.Y<0 ? anchor.Y : _root.Size.Y-anchor.Y);
        var step=UiEditController.GridStep;
        var size=WindowGesture.GridSize(_root,desired.Min((room/step).Floor()*step).Max(Vector2.One*(pitch+gap)));
        bool vertical=dir.X==0;
        b.ResizeAnchor=anchor;
        b.ResizeDirection=dir;
        b.Places.Edit().Columns=ReflowColumns(vertical ? size.Y : size.X,gap,pitch,vertical);
        // Only the live preview may extend beyond the wrapped icons.
        Layout(b,new Vector2(vertical ? 0 : size.X,dir.Y==0 ? 0 : size.Y));
        var frame=b.Frame;
        var pos=anchor-size*(-dir).Max(Vector2.Zero)+(size-frame.Size)*dir.Max(Vector2.Zero);
        frame.Position=WindowGesture.GridPosition(_root,frame.Size,pos);
        b.Places.MoveTo(frame.Position,frame.Size);
    }

    private void AddBar(HotbarSave data)
    {
        var frame=Box(_root,0,0,Cell,Cell,"0e1018f4","735d37",12);
        frame.MouseFilter=Control.MouseFilterEnum.Stop;
        var extension=Box(frame,0,0,Cell,Cell,"0e1018","735d37",12);
        extension.MouseFilter=Control.MouseFilterEnum.Stop;
        var b=new Bar {Data=data,Frame=frame,Extension=extension};
        if(data.Places is not {Count:>0}) data.Places=[new() { X=data.X,Y=data.Y,Scale=data.Scale,Columns=data.Columns }];
        b.Places=new(_root,frame,data.Places,()=>frame.Size,true) { OldArea=UiEditController.OldArea("actionbar") };
        if(data.Id<=0 || _bars.Exists(o=>o.Data.Id==data.Id)) data.Id=Enumerable.Range(1,_bars.Count+1).First(id=>!_bars.Exists(o=>o.Data.Id==id));
        _bars.Add(b);
        _active??=b;
        b.Gesture=new WindowGesture {
            Reflow=(corner,direction,start,delta)=>ResizeBar(b,corner,direction,start+delta),
            Finished=()=>{
                var dir=b.ResizeDirection;
                if(dir==Vector2.Zero) return;
                b.ResizeDirection=Vector2.Zero;
                Layout(b);
                PlaceBar(b,b.ResizeAnchor-frame.Size*(-dir).Max(Vector2.Zero));
            },
            SidePadding=()=>extension.Visible?Wing*frame.Scale.X:0,
            Locked=()=>b.Data.Locked,
            EmptySlot=hit=>PickedUp?.Invoke()==null && hit is Button btn && Array.IndexOf(b.Buttons,btn) is int i && i>=0 && string.IsNullOrEmpty(b.Data.Slots[i]),
            Changed=(pos,_)=>PlaceBar(b,pos)
        };
        b.Gesture.Bind(frame);
        // Hotbars are saved with the character.
        WindowSnap.Add(new() { Key="hotbar"+data.Id,Root=_root,Panel=frame,Places=b.Places,Hud=true,Locked=()=>b.Data.Locked,
            Fitted=(wide,length)=>Fitted(b,wide,length)?.Size,Fit=(wide,length)=>Fit(b,wide,length),Save=()=>{} });
        extension.GuiInput+=e=>Context(b,-1,e);
        frame.GuiInput+=e=>Context(b,-1,e);
        for(int i=0;i<SlotsPerPage;i++)
        {
            int slot=i;
            var button=b.Buttons[i]=Btn(frame,"",0,0,Cell,Cell,()=>{ if(!TakePickedUp(b,slot)) Activate(b,slot); });
            button.AddToGroup(SlotGroup);
            b.Keys[i]=new KeyLabel(button,Cell);
            HoverCard.Attach(button,()=>Describe(b,slot));
            button.GuiInput+=e=>Context(b,slot,e);
            button.SetDragForwarding(Callable.From<Vector2,Variant>(_=>BeginDrag(b,slot)),Callable.From<Vector2,Variant,bool>((_,payload)=>ReadDrop(payload)!=null),
                Callable.From<Vector2,Variant>((_,payload)=>{
                    if(ReadDrop(payload) is not {} id)return;
                    if(_source is {} source)
                    {
                        source.Data.Slots[_sourceIndex]=b.Data.Slots[slot];
                        if(source!=b)Render(source);
                        _source=null;
                    }
                    Assign(b,slot,id);
                }));
        }
        SetView(b,data.View);
        Render(b);
        MarkMain();
    }
    private string? ReadDrop(Variant data)
    {
        if(data.VariantType!=Variant.Type.String)return null;
        if(DroppedItem(data) is {} item)return item;
        string value=data.AsString();
        if(Macros?.Find(value)!=null || ItemOn(value)!=null || OrderOn(value)!=null) return value;
        return value.StartsWith("spell:",StringComparison.Ordinal) && Available(value[6..]) ? value[6..]:null;
    }
    private Variant BeginDrag(Bar bar,int slot)
    {
        var id=bar.Data.Slots[slot];
        if(string.IsNullOrEmpty(id))return default;
        var macro=Macros?.Find(id);
        var ability=AbilityDatabase.Get(id);
        var item=ItemOn(id);
        var order=OrderOn(id);
        if(macro==null && ability==null && item==null && order==null)return default;
        HideTip();
        _source=bar;
        _sourceIndex=slot;
        _releasedOutside=false;
        var (symbol,tone)=macro!=null ? MacroWindow.Symbol(macro) : order!=null ? (order.Symbol,order.Tone) : item!=null ? CharacterSheetUI.ItemSymbol(item) : SpellBookUI.Symbol(ability!);
        var preview=new Control {MouseFilter=Control.MouseFilterEnum.Ignore};
        Icon(preview,symbol,-32,-32,64,tone);
        bar.Buttons[slot].SetDragPreview(preview);
        return macro!=null || item!=null || order!=null ? id : "spell:"+id;
    }
    public override void _Input(InputEvent input)
    {
        if(_source!=null && input is InputEventMouseButton { ButtonIndex:MouseButton.Left,Pressed:false } release)
            _releasedOutside=!_bars.Any(b=>b.Frame.GetGlobalRect().HasPoint(release.Position));
    }
    public override void _Notification(int what)
    {
        if(what!=Control.NotificationDragEnd || _source is not {} source)return;
        _source=null;
        // Escape and drops on the bar padding leave the original slot intact.
        if(_releasedOutside && _bars.Contains(source))
        {
            source.Data.Slots[_sourceIndex]="";
            Render(source);
        }
    }
    private void Context(Bar b,int slot,InputEvent e)
    {
        if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} mb)return;
        HideTip();
        if(!mb.ShiftPressed && slot>=0 && !string.IsNullOrEmpty(b.Data.Slots[slot]))
        {
            b.Data.Slots[slot]="";
            Render(b);
            return;
        }
        Clear(_menu);
        int y=12;
        Button Item(string text,Action action)
        {
            var btn=Btn(_menu,text,12,y,292,51,()=>{CloseMenu();action();},size:22);
            y+=57;
            return btn;
        }
        Item(b.Data.Locked?"Unlock position":"Lock position",()=>{b.Data.Locked=!b.Data.Locked; b.Extension.Hide(); Render(b);});
        Item("New hotbar",()=>CreateBar(b));
        Section(_menu,"SPACING",20,y+4,272);
        y+=45;
        foreach(var view in new[]{HotbarView.Compact,HotbarView.Default,HotbarView.Comfortable})
        {
            var option=Item(view.ToString(),()=>{ SetView(b,view); WindowSnap.Changed(b.Frame); });
            option.Name="Spacing"+view;
            Mark(option,view==b.Data.View);
        }
        var label=Txt(_menu,$"Icon size   {IconSize(b):0} px",20,y,272,40,21,Gold);
        var slider=At(_menu,new HSlider {MinValue=30,MaxValue=105,Step=5,Value=IconSize(b),
            FocusMode=Control.FocusModeEnum.None},20,y+42,272,34);
        slider.ValueChanged+=value=>{
            var place=b.Places.Edit();
            (place.Scale,place.Exact)=((float)value/Cell,false);
            Layout(b);
            WindowSnap.Changed(b.Frame);
            label.Text=$"Icon size   {IconSize(b):0} px";
        };
        y+=90;
        Item("Delete hotbar",()=>DeleteBar(_bars.IndexOf(b))).Disabled=_bars.Count==1;
        _menu.Size=new(316,y+6);
        _menu.Position=mb.GlobalPosition.Clamp(Vector2.Zero,(_dismiss.Size-_menu.Size).Max(Vector2.Zero));
        _dismiss.MoveToFront();
        _dismiss.Show();
    }
    private void CloseMenu()=>_dismiss.Hide();
    private void Render(Bar b)
    {
        for(int i=0;i<SlotsPerPage;i++)
        {
            var button=b.Buttons[i];
            if(b.Images[i] is {} old){Folio.Discard(old);b.Images[i]=null;}
            b.Counts[i]=null;
            b.Waits[i]=null;
            string id=b.Data.Slots[i];
            if(ItemOn(id) is {} item) { RenderItem(b,i,item); continue; }
            if(OrderOn(id) is {} order) { RenderOrder(b,i,order); continue; }
            if(Macros?.Find(id) is {} macro)
            {
                var (picture,color)=MacroWindow.Symbol(macro);
                b.Images[i]=Icon(button,picture,0,0,Cell,color);
                // Books all look the same, a picked icon speaks for itself.
                if(GameIcons.Picked(macro.Icon)==null) Txt(b.Images[i]!,macro.Name[..Math.Min(3,macro.Name.Length)].ToUpperInvariant(),0,41,Cell,23,17,Gold,true,Center);
                continue;
            }
            if(string.IsNullOrEmpty(id) || AbilityDatabase.Get(id) is not {} a)continue;
            var (symbol,tone)=SpellBookUI.Symbol(a);
            b.Images[i]=Icon(button,symbol,0,0,Cell,tone);
            b.Waits[i]=new CooldownShade(b.Images[i]!,Cell);
        }
    }
    private void HideTip()=>HoverCard.Hide(this);
    private Card[] Describe(Bar b,int index)
    {
        if(_dismiss.Visible)return [];
        var id=b.Data.Slots[index];
        string key=b==_active ? KeyBindings.Name(GameAction.Slot1+index) : "";
        if(ItemOn(id) is {} item) return DescribeItem(item,key);
        if(OrderOn(id) is {} order) return DescribeOrder(order,key);
        if(Macros?.Find(id) is {} macro) return [new Card(MacroWindow.Symbol(macro).Item1,MacroWindow.Symbol(macro).Item2,macro.Name,"Macro",corner:key).Text(string.Join("\n",macro.Script.Split('\n').Take(8)))];
        return !string.IsNullOrEmpty(id) && AbilityDatabase.Get(id) is {} a ? AbilityCards.For(_character,a,key) : [];
    }
    private void Activate(Bar bar,int i)
    {
        string id=bar.Data.Slots[i];
        if(HotkeysEnabled && ItemOn(id) is {} item) { ItemPressed?.Invoke(item.Id); return; }
        if(HotkeysEnabled && OrderOn(id) is {} order) { _engine.OrderPet(order.Order); return; }
        if(HotkeysEnabled && Macros?.Find(id)!=null) { Macros.Start(id); return; }
        if(HotkeysEnabled && Available(id))_engine.TryUseAbility(id);
    }
    public override void _Process(double delta)
    {
        if(!Visible)return;
        var hover=GetViewport().GuiGetHoveredControl();
        foreach(var b in _bars)
        {
            var extend=b.Data.View==HotbarView.Compact && !b.Data.Locked &&
                (b.Gesture.Held || hover==b.Frame || (hover!=null && b.Frame.IsAncestorOf(hover)));
            if(b.Extension.Visible!=extend)b.Extension.Visible=extend;
        }
        UpdateItems(delta);
        foreach(var b in _bars)
        for(int i=0;i<SlotsPerPage;i++)
        {
            string id=b.Data.Slots[i];
            b.Keys[i].Beside(b.Waits[i]?.Time ?? "");
            if(b.Images[i] is not {} image)continue;
            if(ItemOn(id) is {} item) { image.Modulate=ItemTint(item,b.Counts[i]); if(b.Waits[i] is {} rest) { var (left,share)=_engine.ItemWait(item); rest.Set(left,share); } continue; }
            if(OrderOn(id) is {} order) { image.Modulate=OrderTint(order); continue; }
            if(id.StartsWith("macro:"))continue;
            bool known=_character.KnowsAbility(id);
            b.Waits[i]?.Set(known ? _engine.GetCooldownRemaining(id) : 0f,_engine.GetCooldownShare(id));
            image.Modulate=!known ? new Color(.44f,.44f,.48f)
                :_engine.ActiveSong?.Id==id ? new Color(1.1f,1f,.6f)
                :_engine.ActiveCast?.Id==id ? new Color(.62f,.86f,1.15f):Colors.White;
        }
    }
    public override void _UnhandledInput(InputEvent e)
    {
        if(_dismiss.Visible && e is InputEventKey {Pressed:true,Echo:false} k && (k.PhysicalKeycode==Key.Escape || k.Keycode==Key.Escape)){CloseMenu();GetViewport().SetInputAsHandled();return;}
        if(!HotkeysEnabled || !Visible || _active==null || e is InputEventWithModifiers {MetaPressed:true} || KeyBindings.Pressed(e) is not {} action)return;
        if(action is GameAction.PreviousHotbar or GameAction.NextHotbar)
        {
            int index=(_bars.IndexOf(_active)+(action==GameAction.PreviousHotbar?-1:1)+_bars.Count)%_bars.Count;
            _active=_bars[index];
            HideTip();
            MarkMain();
        }
        else if(action is >=GameAction.Slot1 and <=GameAction.Slot12)Activate(_active,action-GameAction.Slot1);
        else return;
        GetViewport().SetInputAsHandled();
    }

}
