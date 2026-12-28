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
    private Panel? _tip;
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
    }
    public int TotalKnownCount=>_known.Count;
    public int PageCount=>_bars.Count;
    public int SlotCount=>_bars.Sum(b=>b.Data.Slots.Count(id=>!string.IsNullOrEmpty(id)));
    public bool HotkeysEnabled {get;set;}=true;
    internal Rect2? TooltipBounds=>_tip?.GetGlobalRect();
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
    public override void _ExitTree()=>_character.Changed-=OnChanged;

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

    internal HotbarSave[] Snapshot()=>_bars.Select(b=>new HotbarSave{ Places=b.Places.Copy(),X=b.Places.Current.X,Y=b.Places.Current.Y,Scale=b.Places.Current.Scale,Columns=b.Places.Current.Columns,Locked=b.Data.Locked,View=b.Data.View,Slots=b.Data.Slots.ToArray() }).ToArray();
    internal void Restore(HotbarSave[]? saved,string[] legacy)
    {
        CloseMenu();
        foreach(var b in _bars)b.Frame.QueueFree();
        _bars.Clear(); _active=null;
        foreach(var data in saved??[])
        {
            if(data?.Slots==null)continue;
            var slots=new string[SlotsPerPage];
            Array.Copy(data.Slots,slots,Math.Min(slots.Length,data.Slots.Length));
            data.Slots=slots;
            AddBar(data);
        }
        if(_bars.Count==0 && legacy.Any(Available))
        {
            var first=new HotbarSave();
            Array.Copy(legacy,first.Slots,Math.Min(legacy.Length,SlotsPerPage));
            AddBar(first);
        }
        Refresh();
    }

    private bool Available(string? id)=>!string.IsNullOrEmpty(id) && AbilityDatabase.Get(id) is {} a && _character.CanUse(a);
    private void SetView(Bar b,HotbarView view)
    {
        b.Data.View=view;
        b.Extension.Hide();
        Layout(b);
    }
    private static int Gap(Bar b) => b.Data.View switch { HotbarView.Compact=>0, HotbarView.Comfortable=>15, _=>5 };
    private static int IconSize(Bar b) => (int)UiEditController.Snap(Math.Clamp(Cell*b.Places.Current.Scale,30,105));
    private void Layout(Bar b,Vector2 preview=default)
    {
        if (_root.Size.X<1 || _root.Size.Y<1) return;
        int gap=Gap(b), cell=IconSize(b), pitch=cell+gap;
        int maxCols=Math.Clamp((int)(_root.Size.X-gap)/pitch,1,SlotsPerPage);
        int maxRows=Math.Max(1,(int)(_root.Size.Y-gap)/pitch);
        int cols=Math.Clamp(b.Places.Current.Columns,Math.Min(maxCols,(SlotsPerPage+maxRows-1)/maxRows),maxCols);
        int rows=(SlotsPerPage+cols-1)/cols;
        var size=WindowGesture.GridSize(_root,new Vector2(cols*pitch+gap,rows*pitch+gap).Max(preview));
        b.Frame.Size=size;
        b.Extension.Position=new Vector2(-Wing,0);
        b.Extension.Size=size+new Vector2(2*Wing,0);
        for(int i=0;i<SlotsPerPage;i++)
        {
            b.Buttons[i].Position=new Vector2(gap+i%cols*pitch,gap+i/cols*pitch);
            b.Buttons[i].Scale=Vector2.One*(cell/(float)Cell);
        }
        b.Frame.Position=WindowGesture.GridPosition(_root,size,b.Places.Position(size));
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
        b.Frame.QueueFree();
        if(_active==b)_active=_bars[0];
        HideTip();
        foreach(var bar in _bars)Render(bar);
    }
    internal static int ReflowColumns(float available,int gap,int pitch,bool vertical,int slots=SlotsPerPage)
    {
        int count=Math.Clamp((int)MathF.Floor((available-gap)/pitch),1,slots);
        return vertical ? (slots+count-1)/count : count;
    }

    private void ResizeBar(Bar b,Vector2 anchor,Vector2 dir,Vector2 desired)
    {
        HideTip();
        int gap=Gap(b), pitch=IconSize(b)+gap;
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
        extension.GuiInput+=e=>Context(b,-1,e);
        frame.GuiInput+=e=>Context(b,-1,e);
        for(int i=0;i<SlotsPerPage;i++)
        {
            int slot=i;
            var button=b.Buttons[i]=Btn(frame,"",0,0,Cell,Cell,()=>{ if(!TakePickedUp(b,slot)) Activate(b,slot); });
            button.AddToGroup(SlotGroup);
            button.MouseEntered+=()=>ShowTip(b,slot);
            button.MouseExited+=HideTip;
            FollowRow(button,()=>_tip);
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
        bool macro=Macros?.Find(id)!=null;
        var ability=AbilityDatabase.Get(id);
        var item=ItemOn(id);
        var order=OrderOn(id);
        if(!macro && ability==null && item==null && order==null)return default;
        HideTip();
        _source=bar;
        _sourceIndex=slot;
        _releasedOutside=false;
        var (symbol,tone)=macro ? ("book",5) : order!=null ? (order.Symbol,order.Tone) : item!=null ? CharacterSheetUI.ItemSymbol(item) : SpellBookUI.Symbol(ability!);
        var preview=new Control {MouseFilter=Control.MouseFilterEnum.Ignore};
        Icon(preview,symbol,-32,-32,64,tone);
        bar.Buttons[slot].SetDragPreview(preview);
        return macro || item!=null || order!=null ? id : "spell:"+id;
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
            var option=Item(view.ToString(),()=>SetView(b,view));
            option.Name="Spacing"+view;
            Mark(option,view==b.Data.View);
        }
        var label=Txt(_menu,$"Icon size   {IconSize(b)} px",20,y,272,40,21,Gold);
        var slider=At(_menu,new HSlider {MinValue=30,MaxValue=105,Step=5,Value=IconSize(b),
            FocusMode=Control.FocusModeEnum.None},20,y+42,272,34);
        slider.ValueChanged+=value=>{
            b.Places.Edit().Scale=(float)value/Cell;
            Layout(b);
            label.Text=$"Icon size   {IconSize(b)} px";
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
            if(b.Images[i] is {} old){old.Hide();old.QueueFree();b.Images[i]=null;}
            b.Counts[i]=null;
            b.Waits[i]=null;
            string id=b.Data.Slots[i];
            if(ItemOn(id) is {} item) { RenderItem(b,i,item); continue; }
            if(OrderOn(id) is {} order) { RenderOrder(b,i,order); continue; }
            if(Macros?.Find(id) is {} macro)
            {
                b.Images[i]=Icon(button,"book",0,0,Cell,5);
                Txt(b.Images[i]!,macro.Name[..Math.Min(3,macro.Name.Length)].ToUpperInvariant(),0,41,Cell,23,17,Gold,true,Center);
                continue;
            }
            if(string.IsNullOrEmpty(id) || AbilityDatabase.Get(id) is not {} a)continue;
            var (symbol,tone)=SpellBookUI.Symbol(a);
            b.Images[i]=Icon(button,symbol,0,0,Cell,tone);
            b.Waits[i]=new CooldownShade(b.Images[i]!,Cell);
        }
    }
    private void HideTip(){_tip?.Hide();_tip?.QueueFree();_tip=null;}
    private void ShowTip(Bar b,int index)
    {
        HideTip();
        if(_dismiss.Visible || GetViewport().GuiIsDragging())return;
        var id=b.Data.Slots[index];
        if(ItemOn(id) is {} item) { ShowItemTip(b,index,item); return; }
        if(OrderOn(id) is {} order) { ShowOrderTip(b,index,order); return; }
        if(Macros?.Find(id) is {} macro)
        {
            _tip=Tip(_top,560,"book",5,macro.Name,"Macro");
            var steps=Txt(_tip,string.Join("\n",macro.Script.Split('\n').Take(8)),32,146,498,80,22,White,wrap:true);
            _tip.Size=new(560,180+Math.Max(80,steps.GetMinimumSize().Y));
            Follow(_tip,_top.GetLocalMousePosition());
            return;
        }
        if(string.IsNullOrEmpty(id)||AbilityDatabase.Get(id) is not {} a)return;
        var (symbol,tone)=SpellBookUI.Symbol(a);
        string key=b==_active?"   ·   "+KeyBindings.Name(GameAction.Slot1+index):"";
        var t=_tip=Tip(_top,640,symbol,tone,a.Name,$"{a.Kind}   ·   Level {a.Level}{key}");
        var body=Txt(t,BuildTooltip(a).Split('\n',2).Last(),34,160,570,80,24,White,wrap:true);
        t.Size=new(640,202+Math.Max(80,body.GetMinimumSize().Y));
        Follow(t,_top.GetLocalMousePosition());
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
            if(b.Images[i] is not {} image)continue;
            if(ItemOn(id) is {} item) { image.Modulate=ItemTint(item,b.Counts[i]); continue; }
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
            foreach(var b in _bars)b.Frame.AddThemeStyleboxOverride("panel",Style("0e1018f4",b==_active?Gold:"735d37",18));
        }
        else if(action is >=GameAction.Slot1 and <=GameAction.Slot12)Activate(_active,action-GameAction.Slot1);
        else return;
        GetViewport().SetInputAsHandled();
    }
    private static string BuildTooltip(AbilityDef ability)
    {
        var lines = new List<string>
        {
            $"{ability.Name}  (L{ability.Level} {ability.Kind})",
        };
        if (ability.ManaCost > 0f) lines.Add($"Mana: {ability.ManaCost:0}");
        if (SpellReagents.Line(ability) is { } reagents) lines.Add(reagents + ".");
        if (ability.CastTimeSeconds > 0.001f) lines.Add($"Cast time: {ability.CastTimeSeconds:0.#}s");
        else lines.Add("Instant");
        if (ability.RecastSeconds > 0.001f) lines.Add($"Recast: {ability.RecastSeconds:0.#}s");
        if (ability.DurationSeconds > 0.001f) lines.Add($"Duration: {ability.DurationSeconds:0}s");
        if (ability.School != MagicSchool.None) lines.Add($"School: {ability.School}");
        if (ability.Kind == AbilityKind.Song && ability.InstrumentType != BardInstrument.None)
            lines.Add($"Instrument: {ability.InstrumentType}");
        if (ability.TargetType != AbilityTarget.Self) lines.Add($"Target: {ability.TargetType}");
        if (!string.IsNullOrWhiteSpace(ability.Description)) lines.Add(ability.Description);
        return string.Join("\n", lines);
    }

}
